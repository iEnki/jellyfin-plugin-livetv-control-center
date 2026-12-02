using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Jellyfin.Data.Enums;
using Jellyfin.Plugin.LiveTvGroups.Channel;
using Jellyfin.Plugin.LiveTvGroups.Services;
using MediaBrowser.Controller.Entities;
using MediaBrowser.Controller.Library;
using MediaBrowser.Controller.LiveTv;
using MediaBrowser.Model.Dto;
using MediaBrowser.Model.Querying;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;

namespace Jellyfin.Plugin.LiveTvGroups.Api;

/// <summary>
/// Presents the plugin channel as ordinary folders to Wholphin, which cannot navigate Jellyfin channel items.
/// </summary>
public sealed class WholphinCompatibilityFilter : IAsyncActionFilter, IOrderedFilter
{
    private readonly ILibraryManager _library;
    private readonly ILogger<WholphinCompatibilityFilter> _logger;
    private readonly Func<bool> _targetsEnabled;
    private readonly Func<BaseItem?> _liveTvView;

    /// <summary>
    /// Initializes a new instance of the <see cref="WholphinCompatibilityFilter"/> class.
    /// </summary>
    public WholphinCompatibilityFilter(ILibraryManager library, ILiveTvManager liveTv, ILogger<WholphinCompatibilityFilter> logger)
        : this(library, logger, WholphinTargetsEnabled, () => liveTv.GetInternalLiveTvFolder(CancellationToken.None))
    {
    }

    internal WholphinCompatibilityFilter(ILibraryManager library, ILogger<WholphinCompatibilityFilter> logger, Func<bool> targetsEnabled,
        Func<BaseItem?>? liveTvView = null)
    {
        _library = library;
        _logger = logger;
        _targetsEnabled = targetsEnabled;
        _liveTvView = liveTvView ?? (() => null);
    }

    /// <summary>
    /// Runs outside the native-guide action filter so its response changes can be adapted for Wholphin.
    /// </summary>
    public int Order => -850;

    /// <inheritdoc />
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var descriptor = context.ActionDescriptor as ControllerActionDescriptor;
        var controller = descriptor?.ControllerTypeInfo.FullName;
        var isViews = controller == "Jellyfin.Api.Controllers.UserViewsController" && descriptor?.ActionName is "GetUserViews" or "GetUserViewsLegacy";
        var isItems = controller == "Jellyfin.Api.Controllers.ItemsController"
            && descriptor?.ActionName is "GetItems" or "GetItemsByUserIdLegacy";
        var principal = context.HttpContext.User;

        if ((!isViews && !isItems)
            || principal.Identity?.IsAuthenticated != true
            || !PlayerService.IsWholphinClient(principal.FindFirst("Jellyfin-Client")?.Value)
            || !string.Equals(principal.FindFirst("Jellyfin-IsApiKey")?.Value, "False", StringComparison.OrdinalIgnoreCase)
            || !Guid.TryParse(principal.FindFirst("Jellyfin-UserId")?.Value, out var userId)
            || userId == Guid.Empty
            || (context.ActionArguments.TryGetValue("userId", out var requested)
                && requested is Guid requestedUser && requestedUser != userId))
        {
            await next().ConfigureAwait(false);
            return;
        }

        var executed = await next().ConfigureAwait(false);
        if (executed.Exception is not null || executed.Canceled
            || executed.Result is not ObjectResult result
            || (result.StatusCode is int status && status != 200)
            || result.Value is not QueryResult<BaseItemDto> query)
        {
            return;
        }

        try
        {
            var pluginId = GroupsChannel.GetInternalId(_library);
            if (isViews)
            {
                RewriteViews(result, query, pluginId);
                return;
            }

            if (!_targetsEnabled()
                || !context.ActionArguments.TryGetValue("parentId", out var parentValue)
                || parentValue is not Guid parentId)
            {
                return;
            }

            if (parentId == pluginId)
            {
                RewriteFolders(query.Items);
                return;
            }

            if (_library.GetItemById(parentId) is not Folder parent || parent.ChannelId != pluginId
                || (!GroupsChannel.TryParseGroupFolderId(parent.ExternalId, out _)
                    && !NativeGuideActionRoute.TryParse(parent.ExternalId, out _)))
            {
                return;
            }

            RewriteFolders(query.Items);
            if (context.HttpContext.Items.TryGetValue(NativeGuideActionFilter.ActionResultKey, out var appliedValue)
                && appliedValue is NativeGuideActionResult applied
                && query.Items.FirstOrDefault(item => item.IsFolder == true) is { } confirmation)
            {
                var language = context.HttpContext.Request.Headers.AcceptLanguage.ToString();
                confirmation.Name = applied.GroupId is null
                    ? PluginLocalization.Text("All channels selected for this TV", language)
                    : PluginLocalization.Text("Group selected for this TV: ", language) + applied.GroupName;
                confirmation.Overview = PluginLocalization.Text("Open Live TV → TV Guide", language) + ". "
                    + PluginLocalization.Text("The native TV guide opens in ordinary Live TV. Select TV Guide there. Reopen the app if its old channel list remains cached.", language);
                // Wholphin ignores server navigation commands. Its own Live TV page opens on the TV Guide tab,
                // so offer the real Live TV view as the first, focused tile: one click to the filtered guide.
                var guide = LiveTvGuideTile(confirmation, language);
                BaseItemDto[] items = guide is null ? [confirmation] : [guide, confirmation];
                result.Value = new QueryResult<BaseItemDto>(items)
                {
                    StartIndex = query.StartIndex,
                    TotalRecordCount = items.Length
                };
            }
        }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            _logger.LogWarning(error, "Wholphin channel compatibility failed; the original Jellyfin response was retained.");
        }
    }

    private BaseItemDto? LiveTvGuideTile(BaseItemDto confirmation, string language)
    {
        BaseItem? view;
        try { view = _liveTvView(); }
        catch (Exception error) when (error is not OperationCanceledException)
        {
            _logger.LogDebug(error, "Live TV view unavailable for the Wholphin TV guide tile.");
            return null;
        }

        if (view is not UserView { CollectionType: CollectionType.livetv } || view.Id == Guid.Empty)
        {
            return null;
        }

        // Wholphin routes UserView items with collection type livetv to its Live TV page (TV Guide tab).
        return new BaseItemDto
        {
            Id = view.Id,
            ServerId = confirmation.ServerId,
            Name = PluginLocalization.Text("Open TV Guide", language),
            Overview = PluginLocalization.Text("Opens Live TV with the TV Guide. It shows only the selected group's channels on this TV.", language),
            Type = BaseItemKind.UserView,
            CollectionType = CollectionType.livetv,
            IsFolder = true,
            DisplayPreferencesId = view.DisplayPreferencesId.ToString("N", System.Globalization.CultureInfo.InvariantCulture)
        };
    }

    internal static bool WholphinTargetsEnabled()
        => Plugin.Instance?.Configuration.EnableWholphinTargets != false;

    private void RewriteViews(ObjectResult result, QueryResult<BaseItemDto> query, Guid pluginId)
    {
        var items = query.Items.ToList();
        var plugin = items.FirstOrDefault(item => item.Id == pluginId);
        if (plugin is null)
        {
            return;
        }

        if (!_targetsEnabled())
        {
            items.Remove(plugin);
            result.Value = new QueryResult<BaseItemDto>(items.ToArray())
            {
                StartIndex = query.StartIndex,
                TotalRecordCount = Math.Max(0, query.TotalRecordCount - 1)
            };
            return;
        }

        // Wholphin shows only supported collection types in its navigation drawer.
        MakeFolder(plugin, BaseItemKind.CollectionFolder, CollectionType.folders);
    }

    private static void RewriteFolders(IReadOnlyList<BaseItemDto> items)
    {
        foreach (var item in items.Where(item => item.IsFolder == true))
        {
            // Folders would make Wholphin request includeItemTypes=Folder, but
            // the underlying objects are ChannelFolderItem until this filter runs.
            MakeFolder(item, BaseItemKind.Folder, CollectionType.unknown);
        }
    }

    private static void MakeFolder(BaseItemDto item, BaseItemKind kind, CollectionType collectionType)
    {
        item.Type = kind;
        item.CollectionType = collectionType;
        item.IsFolder = true;
    }
}
