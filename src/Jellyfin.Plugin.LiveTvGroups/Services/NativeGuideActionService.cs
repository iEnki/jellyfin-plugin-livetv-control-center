using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Data;
using Jellyfin.Data.Enums;
using Jellyfin.Database.Implementations.Enums;
using Jellyfin.Plugin.LiveTvGroups.Channel;
using MediaBrowser.Controller.Channels;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.LiveTv;
using MediaBrowser.Controller.Net;
using MediaBrowser.Controller.Session;
using MediaBrowser.Model.Channels;
using MediaBrowser.Model.Session;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.LiveTvGroups.Services;

/// <summary>Handles authenticated TV group and guide-folder visits without relying on provider cache execution.</summary>
public sealed class NativeGuideActionService(GroupService groups, IServiceProvider services,
    ILogger<NativeGuideActionService> logger) : IDisposable
{
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly Dictionary<(Guid UserId, string DeviceId), (Guid GroupId, DateTimeOffset At, bool Sent)> _recent = [];

    public async Task<NativeGuideActionResult?> OpenAsync(HttpContext http, Guid parentId, Guid? requestedChannel)
    {
        var client = http.User.FindFirst("Jellyfin-Client")?.Value;
        if (http.User.Identity?.IsAuthenticated != true || http.User.FindFirst("Jellyfin-IsApiKey")?.Value != "False"
            || !PlayerService.IsNativeGuideClient(client)) return null;
        var device = http.User.FindFirst("Jellyfin-DeviceId")?.Value;
        if (!Guid.TryParse(http.User.FindFirst("Jellyfin-UserId")?.Value, out var userId)
            || userId == Guid.Empty || string.IsNullOrWhiteSpace(device) || device.Length > 512) return null;
        var library = services.GetRequiredService<ILibraryManager>();
        var pluginId = GroupsChannel.GetInternalId(library);
        var parent = library.GetItemById(parentId);
        if (parent is not Folder || parent.ChannelId != pluginId
            || (requestedChannel is not null && requestedChannel != pluginId)) return null;
        // The group's existing folder ID must stay stable for playlists and saved app items.
        // Opening it on Android TV now performs the same validated action as its nested guide folder.
        Guid? groupId;
        var directGroup = !NativeGuideActionRoute.TryParse(parent.ExternalId, out groupId);
        if (directGroup)
        {
            if (!GroupsChannel.TryParseGroupFolderId(parent.ExternalId, out var selectedGroup)) return null;
            groupId = selectedGroup;
        }
        var user = services.GetRequiredService<IUserManager>().GetUserById(userId);
        if (user is null || user.HasPermission(PermissionKind.IsDisabled) || !user.HasPermission(PermissionKind.EnableLiveTvAccess)) return null;
        var channelList = await services.GetRequiredService<IChannelManager>().GetChannelsInternalAsync(new ChannelQuery { UserId = userId }).ConfigureAwait(false);
        if (!channelList.Items.Any(c => c.Id == pluginId)) return null;
        var auth = await services.GetRequiredService<IAuthorizationContext>().GetAuthorizationInfo(http).ConfigureAwait(false);
        if (auth.IsApiKey || !auth.HasToken || auth.UserId != userId || auth.DeviceId != device) return null;
        var sessions = services.GetRequiredService<ISessionManager>();
        // Token, user and device were verified above. Prefer the device's connected session: Jellyfin builds
        // token sessions from the app name stored at sign-in, so after an app rename (Android TV 0.20:
        // "Jellyfin Android TV" -> "Jellyfin for Android TV") the token lookup creates a second session
        // without the app's WebSocket. Fall back to the token session only when no connected one exists.
        var caller = FindConnectedTvSession(sessions, userId, device, client)
            ?? await sessions.GetSessionByAuthenticationToken(auth.Token, auth.DeviceId,
                http.Connection.RemoteIpAddress?.ToString()).ConfigureAwait(false);
        if (!OwnTvSession(caller, userId, device, client)) return null;
        var scopes = services.GetRequiredService<NativeGuideService>();
        await _gate.WaitAsync(http.RequestAborted).ConfigureAwait(false);
        try
        {
            user = services.GetRequiredService<IUserManager>().GetUserById(userId);
            if (user is null || user.HasPermission(PermissionKind.IsDisabled) || !user.HasPermission(PermissionKind.EnableLiveTvAccess)) return null;
            var group = groupId is null ? null : groups.GetGroups(user).FirstOrDefault(g => g.Id == groupId);
            if (groupId is not null && (group is null || scopes.Resolve(user, groupId.Value) is null)) return null;
            var key = (userId, device);
            if (groupId is not null && _recent.TryGetValue(key, out var previous) && previous.GroupId == groupId
                && DateTimeOffset.UtcNow - previous.At < TimeSpan.FromSeconds(3) && scopes.Get(userId, device) == groupId)
                return new(groupId, group?.Name, previous.Sent, directGroup);

            if (groupId is null) { scopes.Clear(userId, device); _recent.Remove(key); }
            else scopes.Set(user, device, groupId.Value);
            logger.LogInformation("Native TV guide action for user {UserId}, device {DeviceId}, group {GroupId}.", userId, device, groupId);

            // Resolve again: a logout/reconnect must never target another user or device. Only a session of the
            // same user and device with a live controller can receive the navigation command.
            var current = FindConnectedTvSession(sessions, userId, device, client)
                ?? sessions.Sessions.FirstOrDefault(s => s.Id == caller!.Id);
            var sent = false;
            // The official app reports its capabilities only at app start. After a server restart its reconnected
            // session has none until the app is restarted; every official release handles DisplayContent.
            var supportsDisplayContent = current is not null
                && (current.Capabilities.SupportedCommands.Contains(GeneralCommandType.DisplayContent)
                    || current.Capabilities.SupportedCommands.Count == 0);
            var navigable = OwnTvSession(current, userId, device, client) && PlayerService.IsAndroidTv(current!)
                && current!.IsActive && current.SessionControllers.Any(c => c.IsSessionActive) && current.NowPlayingItem is null
                && supportsDisplayContent;
            if (!navigable && PlayerService.IsAndroidTvClient(client))
            {
                logger.LogInformation("Native guide selected for device {DeviceId}, but no connected TV session can open Live TV "
                    + "(session {SessionFound}, client {SessionClient}, active controllers {Controllers}, playing {Playing}, DisplayContent {Supported}). Open Live TV / TV Guide manually.",
                    device, current is not null, current?.Client, current?.SessionControllers.Count(c => c.IsSessionActive) ?? 0,
                    current?.NowPlayingItem is not null, supportsDisplayContent);
            }
            if (navigable && current is not null)
            {
                try
                {
                    var view = services.GetRequiredService<ILiveTvManager>().GetInternalLiveTvFolder(http.RequestAborted);
                    if (view is UserView { CollectionType: CollectionType.livetv } && view.Id != Guid.Empty)
                    {
                        using var timeout = CancellationTokenSource.CreateLinkedTokenSource(http.RequestAborted);
                        timeout.CancelAfter(TimeSpan.FromSeconds(5));
                        await sessions.SendGeneralCommand(current.Id, current.Id, new GeneralCommand(new()
                        {
                            ["ItemId"] = view.Id.ToString("N"), ["ItemType"] = "UserView"
                        }) { Name = GeneralCommandType.DisplayContent, ControllingUserId = userId }, timeout.Token).ConfigureAwait(false);
                        sent = true;
                    }
                }
                catch (Exception error) when (error is not OperationCanceledException || !http.RequestAborted.IsCancellationRequested)
                { logger.LogWarning(error, "Native guide selected, but Live TV navigation was unavailable; open Live TV / TV Guide manually."); }
            }
            // A successful socket send is not proof that the client rendered/navigated the view.
            if (groupId is not null)
            {
                if (_recent.Count >= 256) _recent.Remove(_recent.MinBy(p => p.Value.At).Key);
                _recent[key] = (groupId.Value, DateTimeOffset.UtcNow, sent);
            }
            return new(groupId, group?.Name, sent, directGroup);
        }
        finally { _gate.Release(); }
    }

    public void Dispose() => _gate.Dispose();

    /// <summary>The newest session of this user and device that is connected for remote commands.</summary>
    private static SessionInfo? FindConnectedTvSession(ISessionManager sessions, Guid userId, string device, string? requestClient)
        => sessions.Sessions
            .Where(s => OwnTvSession(s, userId, device, requestClient) && s.IsActive && s.SessionControllers.Any(c => c.IsSessionActive))
            .OrderByDescending(s => s.LastActivityDate)
            .ThenBy(s => s.Id, StringComparer.Ordinal)
            .FirstOrDefault();

    private static bool OwnTvSession(SessionInfo? session, Guid userId, string device, string? requestClient)
        => session is not null && !string.IsNullOrEmpty(session.Id) && session.UserId == userId && session.DeviceId == device
            && ((PlayerService.IsAndroidTvClient(requestClient) && PlayerService.IsAndroidTv(session))
                // This authenticated request is Wholphin's liveness proof. Unlike Android TV navigation,
                // selecting a group does not require a remote-command/WebSocket controller.
                || (PlayerService.IsWholphinClient(requestClient) && PlayerService.IsWholphinClient(session.Client)));
}

public sealed record NativeGuideActionResult(Guid? GroupId, string? GroupName, bool NavigationCommandSent, bool DirectGroupEntry);
