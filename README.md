![Live-TV Control Center banner](assets/Live-TV_Control_Center_Banner.png)

# Live-TV Control Center for Jellyfin

Make Jellyfin's **original TV Guide** easier to use on Android TV and Fire TV: show the channels in one of your groups instead of scrolling through the entire lineup. The familiar channel-and-program timeline remains Jellyfin's own guide. Choose a group on the TV or from the plugin's web page; switch back to all channels whenever you want.

## Main features

- **Native TV Guide with your groups:** Filter the official Jellyfin Android TV / Fire TV guide to one group. From the web page, you can also show the combined channels from **All visible groups**. The selection applies only to that user and TV. [How native guide filtering works](#native-tv-guide-filtering).
- **Your own channel groups:** Create and order personal groups independently of provider categories, or let administrators manage shared groups with user access rules. [Groups and permissions](#personal-and-central-groups).
- **Web EPG and phone remote:** Browse a grouped program timeline in Jellyfin Web or a web-based mobile client, then start or switch channels on a selected Fire TV / Android TV device. [Phone setup](#phone-as-tv-guide-and-remote).
- **Family-friendly channel access:** Administrators can block selected channels for children's accounts across the plugin and ordinary Jellyfin Live TV. [Central channel access](#central-channel-access).
- **Other ways to browse:** Keep group folders and program lists in supported native apps; optionally create group playlists. [Native app support](#native-apps-and-program-lists).
- **Recognizable TV folders:** Built-in artwork distinguishes the control center, created channel groups, the **All channels** reset action, native guide actions and fallback program lists. Editors can upload a separate image for each group. [Group artwork](#group-artwork).

**Stable version: 1.3.1.0** · **Jellyfin: minimum 12.0 (12.1 confirmed)** · **Plugin ABI: 12.0.0.0** · **License: GPL-3.0**

The plugin uses Jellyfin's existing channels and EPG data. Its web guide is separate from Jellyfin's original Live TV guide; the native TV filter changes which channels the original guide shows on the selected TV.

## Contents

- [Screenshots and preview](#screenshots-and-preview)
- [Requirements and client support](#requirements-and-client-support)
- [Installation](#installation)
- [Upgrading](#upgrading)
- [User permissions](#user-permissions)
- [Central channel access](#central-channel-access)
- [Home screen entry](#home-screen-entry)
- [Language and display name](#language-and-display-name)
- [Quick start](#quick-start)
- [Phone as TV guide and remote](#phone-as-tv-guide-and-remote)
- [Personal and central groups](#personal-and-central-groups)
- [Creating and editing groups](#creating-and-editing-groups)
- [Group artwork](#group-artwork)
- [Views and program guide](#views-and-program-guide)
- [Remote playback](#remote-playback)
- [Native TV guide filtering](#native-tv-guide-filtering)
- [Native apps and program lists](#native-apps-and-program-lists)
- [Optional playlists](#optional-playlists)
- [Settings reference](#settings-reference)
- [Data storage and backups](#data-storage-and-backups)
- [Troubleshooting](#troubleshooting)
- [Support](#support)
- [License](#license)

## Screenshots and preview

These screenshots show **Live-TV Control Center 1.1.0.0** in Jellyfin Web. Group names and imported channel and program information come from the server used for the captures. Click an image to view it at full resolution.

### Grouped TV guide

[![Timeline TV guide for a selected channel group, showing logos, programs and navigation](assets/screenshots/tv-guide-epg.png)](assets/screenshots/tv-guide-epg.png)

Browse a group's EPG on a timeline, jump to another day or time, and adjust the guide zoom. Channel logos start playback on the selected device; program cells open Jellyfin's program details.

<details>
<summary>Programs overview</summary>

[![Programs view with Now playing, Up next and Later for the selected group](assets/screenshots/programs-overview.png)](assets/screenshots/programs-overview.png)

See what is on now, what starts next and what airs later across the selected group's channels.

</details>

<details>
<summary>Channels and group membership</summary>

[![Channel cards for a selected group](assets/screenshots/channels-view.png)](assets/screenshots/channels-view.png)

Browse a group's channels with logos and current program information.

[![Choose channels dialog showing the selected channels in a group](assets/screenshots/channel-selection.png)](assets/screenshots/channel-selection.png)

Choose which channels belong to a group.

[![Controls for reordering channels in a group](assets/screenshots/channel-order.png)](assets/screenshots/channel-order.png)

Set the order in which channels appear.

</details>

<details>
<summary>Group management</summary>

[![Manage groups view with channel counts and rename, delete and reorder controls](assets/screenshots/group-management.png)](assets/screenshots/group-management.png)

Create named channel groups and keep them organized.

</details>

<details>
<summary>TV guide and remote playback controls</summary>

[![TV target selector and controls to use the selected group or all channels on the native TV guide](assets/screenshots/native-tv-guide-controls.png)](assets/screenshots/native-tv-guide-controls.png)

Choose a supported TV session, then apply one group or all visible channels to its native guide. The same target can be used for remote playback.

</details>

<details>
<summary>Personal settings</summary>

[![Personal settings for visible groups, default group and view, remembered selection and guide zoom](assets/screenshots/personal-settings.png)](assets/screenshots/personal-settings.png)

Choose visible groups, the default group and view, whether to remember the last selection, and the guide zoom.

</details>

<details>
<summary>Group administration</summary>

[![Administration dialog for personal and centrally managed groups](assets/screenshots/group-administration.png)](assets/screenshots/group-administration.png)

Administrators can switch between personal and centrally managed groups, optionally copying groups in either direction while preserving both collections.

</details>

<details>
<summary>Channel access rule editor</summary>

[![Unsaved example Kinder channel access rule with KiKA selected and account names hidden](assets/screenshots/child-channel-rule-example.png)](assets/screenshots/child-channel-rule-example.png)

The rule editor supports named channel selections and user visibility policies. This **Kinder** example was captured as an unsaved draft; account names were hidden for privacy.

</details>

<details>
<summary>Administrator settings</summary>

[![Plugin settings showing integration status, group administration, TV guide timezone and channel access](assets/screenshots/admin-settings.png)](assets/screenshots/admin-settings.png)

Check web integration status, set the shared display name, choose the group mode and configure the TV app guide timezone.

[![Web and app integration switches, including native app channel and optional playlists](assets/screenshots/web-and-app-integration.png)](assets/screenshots/web-and-app-integration.png)

Control the independent web entry, native app channel and optional playlist mirroring.

</details>

## Requirements and client support

Configure working Live TV in Jellyfin before using the plugin. For program information, configure/import an EPG source and map it to the relevant channels. The plugin does not supply a new XMLTV feed.

| Component/client | Function |
| --- | --- |
| Jellyfin server | Requires at least 12.0; the plugin owner also uses it successfully on 12.1. The package ABI remains 12.0.0.0. |
| Jellyfin Web on desktop/mobile | Independent groups page, timeline guide, group management and remote target selection. |
| Mobile clients loading the server's Jellyfin Web interface | Same web integration when the injected page script is loaded. Fully native clients do not automatically receive this UI. |
| Official Jellyfin Android TV app, including Fire TV | Group folders, native timeline group filtering, program-list fallback and remote playback target with the app in the foreground and its internal player enabled. |
| Wholphin (beta) | Open Live-TV Control Center as a compatible folder, select a group or All channels, then choose the **Open TV Guide** tile shown first to open Wholphin's Live TV guide. Web/mobile selection remains available. |
| Other apps with channel support | Group folders and native program lists, subject to the client's channel capabilities. |
| Playlist-based apps | Optional mirrored group playlists, subject to the client's support for these media items. |
| File Transformation plugin | Required for injecting the independent web interface. |
| Plugin Pages 3.x | Optional user-menu shortcut; does not replace File Transformation. |

The [Universal Plugin Repository](https://github.com/0belous/Jellyfin-Universal-Plugin-Repo#jellyfin-compatibility) already includes this stable repository. Its checkmarks compare the server version with each release's `targetAbi`; they are a version-match indicator, not a complete record of tested versions. The 1.3.0.0 release keeps `targetAbi: 12.0.0.0` so Jellyfin 12.0 can install it. A Jellyfin 12.1 server therefore receives one checkmark even though the plugin owner has confirmed it works on 12.1. Two or three checkmarks for 12.1 would require a separately declared 12.1-targeted release without dropping the 12.0-compatible release. Do not raise this single package's minimum ABI solely to change the badge.

Remote playback requires the internal player in the official Jellyfin Android TV app. External players are not supported.

The interface supports English and German. This documentation uses the English labels.

## Installation

### Stable plugin repository

1. Open **Dashboard → Plugins → Repositories** and add a repository using this URL:

   ```text
   https://github.com/iEnki/jellyfin-plugin-livetv-control-center/releases/latest/download/manifest.json
   ```

2. Add the File Transformation repository:

   ```text
   https://www.iamparadox.dev/jellyfin/plugins/manifest.json
   ```

3. Install **Live-TV Control Center** and a **File Transformation** version compatible with your Jellyfin server.
4. Restart Jellyfin.
5. Open **Dashboard → Plugins → Live-TV Control Center**. Verify web integration is enabled and check the integration status.
6. Grant intended users access to the **Live-TV Control Center** channel; see [User permissions](#user-permissions).
7. Reload Jellyfin Web or close/reopen the web-based mobile client. Open **Live-TV Control Center** under **My Media** or the client's channel/library section.

When compatible Plugin Pages is installed and web integration is registered, a user-menu shortcut is registered automatically. The channel/library entry remains available without Plugin Pages.

### Optional beta repository

To test features before their stable release, add this separate repository under **Dashboard → Plugins → Repositories**:

```text
https://github.com/iEnki/jellyfin-plugin-livetv-control-center/releases/download/beta-channel/manifest-beta.json
```

Development for future betas happens on the [beta branch](https://github.com/iEnki/jellyfin-plugin-livetv-control-center/tree/beta). Jellyfin requires four-part versions. After stable 1.3.1.0, use 1.3.1.1-beta, 1.3.1.2-beta, and so on: only the fourth number advances during beta testing. The next stable version must be numerically higher than the highest beta, for example 1.3.2.0, so Jellyfin offers the upgrade automatically.

Install or update **Live-TV Control Center** from the plugin catalog and restart Jellyfin. Beta builds use the same plugin identity and preserve existing settings and groups. The beta catalog lists only the latest beta; the stable catalog lists stable releases separately.

Stable 1.3.1.0 has a higher numeric version than the tested 1.3.0.3 beta, so Jellyfin can offer it as an update. Remove the beta repository to stop future beta offers.

### Manual installation

1. Download the plugin ZIP from the [latest release](https://github.com/iEnki/jellyfin-plugin-livetv-control-center/releases/latest).
2. Stop Jellyfin and preserve the plugin data/configuration.
3. Move the older binary installation outside the scanned plugins directory.
4. Create a folder such as `Live-TV Control Center_<version>` inside Jellyfin's plugins directory.
5. Extract all files from the ZIP into it: `Jellyfin.Plugin.LiveTvGroups.dll`, `meta.json`, and `Live-TV_Control_Center_Logo.png` in builds that include the logo. Keep only one installed binary copy.
6. Start Jellyfin and confirm the installed version.

The package contains matching plugin identity/version metadata and automatic update support. Builds with logo support also include `Live-TV_Control_Center_Logo.png`. Add the stable repository to receive subsequent stable updates.

### Moving from Live-TV Groups 0.4.x

**Live-TV Control Center 1.0.0.0 is an in-place update of Live-TV Groups.** It keeps the same Jellyfin plugin ID, assembly and stored group/configuration identities so your existing groups, permissions, preferences and native-guide selections can be reused. Add the new stable repository URL above, then update the existing plugin to 1.0.0.0 and restart Jellyfin. Remove the old `jellyfin-plugin-livetv-groups` repository afterward to avoid competing update sources; do not install a second plugin copy. This new catalog starts at 1.0.0.0; older 0.x packages are not required to update an existing installation. Back up your plugin configuration and data before a manual replacement.

If you set a custom **Display name**, that preference stays in place. Clear it under **Dashboard → Plugins → Live-TV Control Center** if you want the new default name to appear in the channel and web menu.
## Upgrading

Install updates from the plugin catalog under **Dashboard → Plugins**.

Install the offered update and restart Jellyfin. Your groups, channel order, access rules, display preferences and selected player are preserved.

Reload the browser/mobile web client and fully close/reopen the TV app to clear stale scripts and listings.

For upgrades from older stable versions, personal groups are preserved and personal mode remains the default. Central mode is an explicit administrator choice.

The previous 0.2.x native filter settings and guide-group selections remain inactive. The native-guide selection introduced in 0.4.0.0 remains per user and TV device. Existing selections are preserved; installing the plugin does not automatically filter original Live TV.

## User permissions

Jellyfin channel access and plugin group visibility are separate permission layers.

### Allow access to the plugin channel

An ordinary user needs Live TV access **and** access to the separate plugin channel:

1. Open **Dashboard → Users → affected user → Access**.
2. Under **Channels**, explicitly allow **Live-TV Control Center**, or choose an appropriate all-channels policy.
3. Save.
4. Sign the user out and back in.

A user may be allowed to watch ordinary Live TV while the plugin entry is missing under My Media. Granting the plugin channel resolves that case.

Jellyfin media playback rights, disabled-account restrictions, channel access and parental controls continue to apply.

### Group visibility

- Personal mode exposes that user's own groups.
- Central mode exposes groups allowed by their user policies.
- Administrators retain access to manage all central groups.
- Personal display hiding is a preference; administrator group exclusions are access rules.

Group rules apply to the plugin guide, native group/EPG folders, plugin stream resolution/opening and central-group remote playback. They do not remove access to the same channels in original Jellyfin Live TV. A channel also present in another allowed group remains accessible through that group.

Group visibility alone does not restrict original Live TV. For server-wide channel restrictions, use [Central channel access](#central-channel-access). This optional feature maintains its own Jellyfin item tags and user blocked-tag preferences while preserving unrelated permissions.

## Central channel access

Administrators can create named channel rules such as **Not suitable for children**, **Sports subscriptions** or **Children's TV**, independently of personal or central group ownership. This feature is **disabled by default**. Installing the update does not add restrictions until an administrator enables and saves them.

A blocked channel is unavailable to that user in channel selection, existing groups, the plugin EPG, ordinary Jellyfin Live TV, native TV listings, playlists, direct item/playback requests and associated recordings. Users cannot bypass a rule by creating a personal group or using another allowed group. Existing Jellyfin Live TV, playback, parental and library permissions still apply: these rules restrict access and never grant missing rights.

### Example: hide unsuitable channels from children

1. Open **Dashboard → Plugins → Live-TV Control Center → Channel access**, or select **Channel access** on the groups page as an administrator.
2. Check **Enable central channel access** and select **New rule**.
3. Enter **Not suitable for children** under **Rule name**.
4. Choose **Everyone except selected users** and check each child's Jellyfin user account. Those users are blocked from the selected channels; other eligible household members keep access. Add new child accounts to this rule when you create them.
5. Search by channel name, number or source; optionally filter by **Source**. Select channels you do not want children to see individually or use **Select filtered channels**. Bulk selection includes all matching results, even when only the first 500 are displayed.
6. Select **Apply rule to draft**. This changes the draft only.
7. Choose a user under **User preview** and review allowed/blocked channels, denial reasons, affected users and active playback. Select **Preview changes** again after editing the draft.
8. Select **Save channel access** to apply the rules. Refresh or reopen clients to remove stale listings.

The same administration screen works in both group modes. **Edit** changes a rule; **Delete** removes it from the draft. Review the preview and save to apply these changes. Closing the dialog discards unsaved changes. A conflict means another change occurred: use **Reload saved settings**, then review and reapply your edits.

### Visibility policies

| Policy | Checked ordinary users | New users |
| --- | --- | --- |
| **Only selected users** | Allowed by this rule; all other ordinary users are blocked. | Blocked until explicitly selected. |
| **Everyone except selected users** | Blocked by this rule; other eligible users are allowed. | Allowed unless another rule or Jellyfin permission blocks them. |

If several rules cover a channel, **any denial takes precedence**. Administrators are exempt from channel-rule denials for management, but their existing Jellyfin permissions still apply. New channels not covered by a rule are immediately visible subject to Jellyfin permissions; the plugin does not automatically decide which channels are suitable for children. Review newly imported channels and add any unsuitable ones to the rule.

Hidden channel references and their positions remain stored in existing groups. Users can edit the channels they are allowed to see without deleting hidden entries. Counts and guides display only accessible channels. Granting access again restores those entries in their saved order.

### Rescans and recordings

Rules identify channels by Jellyfin ID and their service/source and external channel identity. Matching never relies on a channel name alone. After a tuner rescan or IPTV re-import, edit rules marked **Missing source** or **Ambiguous source** and select the intended replacement, or remove the saved reference. Ambiguous matches remain restricted until corrected; identical names from unrelated sources do not inherit a rule.

New recordings made by Jellyfin's built-in DVR capture and persist their source during metadata import, independently of NFO tags. Associated recordings inherit channel restrictions, including direct playback/download requests and recording controls. Old recordings with unknown origin retain their existing Jellyfin permissions. Use **Recording channel assignment → Assign recording** to attribute them manually, then preview and save. Review recordings from third-party DVR providers when source attribution is unavailable. Copies exported outside Jellyfin's recording library require their own library/file access controls.

### Active playback and compatibility

Saving a denial stops the affected Jellyfin playback sessions, HTTP streams and device-specific transcoding jobs. Authorized viewers sharing the tuner are left running. A client may briefly display data already buffered before the change. Remote channel starts and queued playback controls check both the controlling user and the TV's signed-in user.

Native listings use plugin-owned tags and blocked-tag preferences; direct media requests are checked against the authoritative rules. HTTP/HTTPS live-source URLs are delivered through Jellyfin's authenticated proxy without changing the shared tuner source. RTSP/RTMP sources require server remuxing and appropriate Jellyfin playback permissions; test these sources with your TV clients before relying on them. Disabling **Enable central channel access** and saving removes only this feature's owned tags/preferences and preserves unrelated restrictions and stored rules.

After enabling the feature or restarting the server, reopen playback that used a previously cached URL. Unidentified legacy HLS files are refused rather than served without an owner. Subtitle and attachment requests must be authenticated while this feature is enabled; clients that request them anonymously need current authenticated URLs. Server API keys retain their existing privileged server access. If synchronization fails, protected native queries return an error until it succeeds; check Jellyfin logs. Check playback on your devices and sources after changing channel access settings.

## Home screen entry

Administrators can optionally hide the original **Live TV** tile or library button under **My Media**, leaving **Live-TV Control Center** as the entry for browsing grouped channels and their program guide.

1. Open **Dashboard → Plugins → Live-TV Control Center**.
2. Enable **Hide the original Live TV entry on the web home screen** and save.
3. Reload Jellyfin Web or reopen web-based mobile clients.

The option is disabled by default and applies to all users of the web interface. It requires web integration, the app channel and user access to the plugin channel. The original Live TV entry is hidden only when an accessible groups entry is visible in the same My Media section. If that entry is missing or unavailable, original Live TV remains visible.

This changes the web home screen only. The normal Live TV menu, recordings, schedules, permissions and streaming remain available. Native Smart TV, Android TV and Fire TV apps retain their existing home screens, group folders and playback. Fully native mobile clients are also unaffected. Disable the option and reload clients to restore the original web home entry.

## Language and display name

The web page and administrator settings follow the **Display language** selected in Jellyfin. English and German are included; other languages use English interface text. Dates and times follow the active client locale and the documented guide timezone. Channel names, group names and imported EPG titles/descriptions are not translated.

The shared channel/library entry has one name for the server. With no custom name, it uses the server's **Preferred display language**. The web page uses the current client's display language. Native app guide text uses the language sent by the client, falling back to the server language when the client does not supply one.

To choose your own name:

1. Open **Dashboard → Plugins → Live-TV Control Center**.
2. Enter **Display name**, for example **Family TV**. Leave it empty to restore the translated default.
3. Save. The channel/library name updates within approximately 30 seconds.
4. Reload browser/mobile clients or refresh the TV app. Restart Jellyfin to update the optional Plugin Pages menu shortcut.

A custom name is shared by all users and appears in the channel/library entry, web page title and optional menu shortcut. The plugin catalog and dashboard plugin name remain **Live-TV Control Center**. Renaming preserves the channel identity, user permissions, groups and playlist mappings. The maximum length is 100 characters.

## Quick start

### Personal groups

1. Open **Live-TV Control Center → Manage groups**.
2. Select **New group**, enter a name and save.
3. Select **Choose channels**, select/search for channels, and save.
4. Open **TV guide** to view the timeline.

### Shared groups for users

1. As administrator, open **Dashboard → Plugins → Live-TV Control Center**.
2. Under **Group administration**, select **Central groups managed by admins**.
3. If your admin account has personal groups, explicitly choose **Copy my personal groups into central groups** or **Start with new central groups**. The second choice retains your personal groups in storage but hides them while central mode is active.
4. Save, then open **Live-TV Control Center → Manage groups**. If you started without copying, open **Administration** again and choose **Copy my saved personal groups into central groups now** to import them later.
5. Create/edit central groups and configure **User access** per group.
6. Ensure intended users have Jellyfin access to the plugin channel.

The groups-page **Administration** dialog also offers the mode/copy controls.

### Schedule recordings from the web EPG

Select a program in the grouped **TV guide** or **Programs** view to open its recording dialog. You can schedule one program, change its start/end padding, and later edit or cancel the timer. For a series, choose **Series** to configure new episodes, airtime, channels, library duplicates and how many recordings to keep. **Open Jellyfin details** still leads to the ordinary program page. Saving uses Jellyfin's built-in DVR and requires the user's **Manage Live TV recordings** permission; without it, the dialog explains why recording controls are unavailable. The group changes which programs you browse, not the DVR's recording storage or tuner behavior. Native TV apps continue to use their own recording controls.

### Phone as TV guide and remote

Use your phone as a remote to start and switch Live TV channels on your TV. The grouped program guide makes it easier to find what to watch when you have many channels, while the TV continues playing. This works in Jellyfin mobile apps that load the server's web interface and in a mobile browser; see [Requirements and client support](#requirements-and-client-support).

1. Open Jellyfin on Fire TV with the internal player enabled.
2. Use the same Jellyfin account on phone and TV for the simplest setup.
3. On the phone, open **Live-TV Control Center → TV guide**.
4. Refresh devices and choose the TV under **Play on**.
5. Tap a channel number/logo to start it on the TV. The phone keeps the guide open while the TV plays.
6. To switch channels, browse your groups and tap another channel number/logo. Playback changes on the selected TV; the guide remains open on your phone.

## Personal and central groups

| Mode | Collection | Editing | Visibility |
| --- | --- | --- | --- |
| **Personal groups per user** | Separate collection for each user. | The owner edits their own collection. | That user. |
| **Central groups managed by admins** | One shared server-wide collection. | Administrators. | Users allowed per group, plus administrators. |

Switching modes preserves both collections. Enabling central mode does not delete personal groups; returning to personal mode does not delete central groups.

On either switch, administrators choose whether to copy the source collection or continue with the target collection as it is. To bring central groups into your own personal collection, select **Copy central groups into my personal groups** when returning to personal mode. If you skipped the copy, reopen **Administration** in personal mode and select **Copy saved central groups into my personal groups now**. These options are available only to administrators; the reverse copy affects only that admin's personal groups, not other users' collections.

Copies preserve group IDs, channel order and custom group images. Groups already present in the target collection keep their existing settings and image. Neither source collection is deleted or overwritten.

### Central user access

Use **Manage groups → User access** on a central group:

| Policy | Meaning of checked users |
| --- | --- |
| **All users except selected** | Checked users are excluded; other eligible users can see the group. |
| **Selected users only** | Checked users are allowed; other ordinary users cannot see the group. |

Administrators are labeled as always having management access. An explicit exclusion takes precedence over an allowance. A group policy does not grant ordinary Live TV rights to an otherwise restricted/disabled user.

Use **Refresh** on an already open page to reload the current mode and visible groups. Refresh or reopen the TV app if it still shows an older group listing.

## Creating and editing groups

Users with editing permission can:

- Create groups with a nonempty name of up to 100 characters.
- Rename/delete groups.
- Edit an existing group directly with **Edit channels** on its card under **Manage groups**. The saved selection and channel order are loaded for that group. You can also open its **Channels** view and select **Choose channels**.
- Search/select channels that Jellyfin permits the editing user to access.
- Filter the picker with **Selected channels only**.
- Reorder groups by drag-and-drop or up/down buttons.
- Reorder a specific group's channels through **Change order**.
- Open a group directly from its management card.

Deleting a group removes grouping information, not the underlying Jellyfin channels. Obsolete mirrored playlists are removed during synchronization.

**All visible groups** is a combined viewing scope. Channel editing requires a specific group. Central mode gives ordinary users read-only group content, playback controls and personal settings.

## Group artwork

Every plugin folder receives a Primary image that Jellyfin and Wholphin can display without client changes. The control center uses the plugin logo. Created groups use a folder containing several channel tiles, while **All channels** uses an EPG grid with a return arrow to show that this action restores the complete guide. Native guide actions retain the EPG grid, and the fallback program list uses a separate calendar/list symbol. Sender tiles continue to use their original station logos.

Under **Manage groups**, choose **Change image** to upload a PNG, JPEG or WebP file up to 5 MiB. **Use default image** restores the built-in channel-group artwork. Square images with the important subject near the center work best because Wholphin usually crops them into wide cards while Jellyfin TV may show taller cards.

Personal group images belong only to that user. In central mode, only administrators may change group images. Importing personal groups into central management copies their images as well. TV apps may keep an old thumbnail briefly; reopen the folder or app if a changed image is still cached.

## Views and program guide

The selected group applies to all three views. **All visible groups** combines personally visible, authorized groups and removes duplicate channels.

| View | UI label | Content |
| --- | --- | --- |
| Programs | **Programs** | Current, next and later programs in the loaded window. |
| Timeline guide | **TV guide** | Channels/programs on a time axis. |
| Channel cards | **Channels** | Channel numbers/logos and current programs when available. |

### Timeline features

- Six-hour time window and 30-minute time labels.
- Seven calendar-day buttons, date/time inputs and earlier/later navigation.
- **Now** and **Tonight** shortcuts.
- Compact, normal or large zoom.
- Current-time indicator and live-program highlighting.
- Horizontal scrolling with readable captions on narrow screens.
- Preserved group, guide window and scroll state when returning from program details.
- Guide data refresh approximately every five minutes while an active viewing screen is running.

Web times use the device/browser timezone. Native app lists use the administrator's app-guide timezone.

A **program cell/card** opens Jellyfin's ordinary details page. A **channel number/logo** in the guide or a **channel card** starts playback on the chosen target. Playback buttons on native program details belong to Jellyfin and are not redirected by the plugin target selector.

The direct **TV guide** button opens the timeline. A user seeing channel cards in Channels view does not lack EPG permission merely because the timeline is not selected.

### Missing data

The plugin reads Jellyfin's imported EPG. It does not obtain a new XMLTV feed or create catch-up recordings.

Empty rows can mean no programs exist for that channel/time period. The guide reports unresolved saved channels and discarded incomplete program records. A saved group's channel count can exceed the count currently accessible to a restricted user.

## Remote playback

The phone guide acts as a Live TV remote: selecting a channel starts or changes playback on the selected TV, while you keep browsing the grouped schedule on your phone.

### Supported target

The supported remote target is official Jellyfin Android TV / Fire TV, **open in the foreground with the internal player**. No TV wake-up or automatic app launch is provided.

Keep the Jellyfin TV app open on screen. If an external player is configured, switch to the internal player before using remote playback.

### Target selection

- **Play on** chooses the output device.
- **Refresh devices** reloads connected, authorized targets.
- **This device** restores the current browser/mobile client's playback behavior.
- Device ID and server-reported name are saved per user.
- An offline preferred TV remains selected and displays an unavailable warning.
- Remote errors remain on the guide and do not silently fall back to playback on the phone.
- Device discovery refreshes approximately every minute while an active viewing screen is running.

The target list includes connected, authorized players. Official Android TV / Fire TV devices can appear even if the client does not advertise remote-control support.

The preferred device is remembered for each user. Reopening the TV app does not require selecting it again when Jellyfin recognizes the same device.

### Accounts and rights

The simplest configuration uses the same user on phone and TV.

To control a TV signed in as another user, an administrator must allow the controlling account to remotely control other users in Jellyfin's user settings. Both users need Live TV/media playback permission and access to the requested channel. In central mode, both must also have that channel in an authorized group.

### Switching a running channel

Tap the new channel once. The plugin stops the current stream and starts the selected channel after the player is ready. A brief pause while switching is normal.

If the TV disconnects or does not confirm that playback stopped, the guide displays an error. Reopen the TV app, refresh devices and try again.

Successful command delivery does not prove that a tuner stream opened or that video was displayed. Check the TV and server logs if a command succeeds without playback.

This version provides start/switch actions, not a separate pause/volume/stop remote-control panel.

## Native TV guide filtering

**Available in stable 1.2.0.0 for Jellyfin 12.0 and 12.1 / .NET 10.** Install through the [stable repository](#stable-plugin-repository). No additional service, subscription or custom TV app is required.

Using only the TV remote in the official Jellyfin Android TV / Fire TV app:

1. Open **Live-TV Control Center → your created group**. Selecting the group immediately applies its permitted channels to this user and TV and requests navigation to Jellyfin's original **Live TV** view.
2. Select **TV Guide** (**Fernsehprogramm**) in Live TV to see Jellyfin's real channel/time timeline with only that group's original channels. The stock TV app does not expose a direct timeline jump through the server command, so this final selection may still be needed.
3. If automatic navigation is unavailable, open **Live TV → TV Guide** manually; the group selection is retained. The nested **Native TV guide** action remains available to retry.
4. To restore the ordinary channel list, open **Live-TV Control Center → All channels (native guide)** (**Alle Sender (natives Fernsehprogramm)**).

The browsable **Program list (fallback)** / **Programmliste (Fallback)** remains available. The authenticated TV's group response hides direct grouped-channel tiles that may fail to play; internal channel items remain for playlists and other clients. Background channel refreshes and browsing the fallback do not select groups or navigate the TV.

Alternatively, on the plugin's web/mobile page, select one **Group** or **All visible groups**, and your own-user TV under **Play on**, then **Use group on TV** / **Gruppe am TV verwenden**. Open the normal TV Guide on that TV. **All channels on TV** / **Alle Sender am TV** restores the full guide for a currently available target. Merely choosing a group on the web page does not change the TV scope.

**TV target apps:** In the administrator plugin settings, enable Jellyfin Android TV / Fire TV, Wholphin, or both. The switches apply to all users. With only one app enabled, a single available TV is selected automatically. If several TVs of that app are available, choose one under **Play on**; your last available choice is remembered per user. Hidden or disconnected targets cannot start playback or change the guide from the web/mobile page. Keep at least one app enabled.

**Wholphin:** Keep Wholphin open on the TV and signed in as the same Jellyfin user. Open **Live-TV Control Center** in Wholphin, choose a group, then select the focused **Open TV Guide** tile. The plugin presents its channel entry and group entries as standard folders only to Wholphin, avoiding the client's `Unsupported item type: Channel` error. Choosing **All channels (native guide)** clears the device scope and restores the full guide. The web/mobile target workflow remains available.

Wholphin does not accept Jellyfin's `DisplayContent` navigation command, so the TV cannot switch on its own. Instead, the group response lists Jellyfin's Live TV view first as **Open TV Guide**; Wholphin opens it on its TV Guide tab, or on the tab you last used there. If the guide was already open, leave and reopen it to refresh its channel list. No playlist synchronization or custom Wholphin build is required for this folder workflow. The plugin owner tested this flow on a physical Wholphin device.

The selection persists across server restarts until changed, reset or invalidated. A different user, TV/device or non-TV client remains unaffected. Another user's TV cannot receive your group even when remote playback permissions allow controlling it. **All visible groups** applies the union of currently permitted channels from every group visible on your groups page. Groups hidden in **Group settings → Visible groups** and denied shared groups are excluded. A sender appearing in several groups is included once. The active union follows later group, visibility and permission changes on the next native guide reload. **All channels on TV** removes either mode and restores every ordinarily permitted channel, including channels outside groups. If no visible accessible group channels remain, the union is invalidated and ordinary authorized Live TV is retained.

The plugin filters only the normal `LiveTvController.GetLiveTvChannels` response, using authenticated user/device/client claims and current `GroupService` access/resolved original channel IDs. It intersects `QueryResult<BaseItemDto>` before pagination, including requests with omitted pagination parameters. Original sorting, IDs, DTOs and playback are preserved. `/LiveTv/Programs` is unchanged: the stock TV client requests programs for the returned `channelIds`. No virtual channels, TV-provider service or modified Android TV client are used. The native **channel list** is also filtered for that user/device.

Deleted, denied, empty or unresolvable groups restore ordinary authorized Live TV. Plugin failures fail open; Jellyfin and central channel-access restrictions still apply. This feature is a viewing preference, not an access-control boundary. Existing web EPG and native fallback keep their behavior.

**Limitations:** group selection is outside the native timeline. In the official Android TV / Fire TV app, `DisplayContent` opens ordinary Live TV and may still require selecting **TV Guide**. Wholphin does not support that command; after selecting a group, use its **Open TV Guide** tile to reach **Live TV → TV Guide**. Automatic navigation in the official app is skipped while playback is active/paused or the client's live connection/command support is unavailable. A successful command send does not prove that the app navigated. Close/reopen a previously cached guide or the app if its old channel list remains visible. Server/controller integration, command payloads and browser flows are tested; the plugin owner has confirmed native guide filtering and playback on their Fire TV. Other client/device combinations may behave differently.

This release also fixes recognition of actual official client names **Android TV** and **Jellyfin for Android TV**, alongside the prior **Jellyfin Android TV** name (and the official current debug name). A connected TV reporting no remote-control flag is still discovered through this exact client fallback. Device names are never used as identity; remote playback still requires authorized users/channels and a live command connection.


### Native guide API

All endpoints require an authenticated non-API-key user with Live TV access. There is no caller-supplied UserId. For a supported TV guide client's current authenticated device, use `GET`, `PUT` or `DELETE /LiveTvGroups/NativeGuide`. For an own-user target selected from the existing player list, use:

| Method | Endpoint | Result |
| --- | --- | --- |
| GET | `/LiveTvGroups/NativeGuide/Devices/{deviceId}` | `{ DeviceId, GroupId, AllVisibleGroups, Enabled }`; invalid selection is removed. |
| PUT | `/LiveTvGroups/NativeGuide/Devices/{deviceId}` | Body `{ "GroupId": "<group UUID>" }` for one group, or `{ "AllVisibleGroups": true }` for the current visible-group union; requires an eligible active official Android TV or Wholphin session signed into the caller's user. |
| DELETE | `/LiveTvGroups/NativeGuide/Devices/{deviceId}` | Remove only the caller's device selection, including offline devices. |

PUT/DELETE return 204 on success. Mixed/missing selections return 400. Invalid/empty selections return 404; unavailable or other-user targets return 409. Device IDs are Jellyfin device IDs, not device names or session IDs. Data is stored in the existing per-user JSON file under `NativeGuideScopes` (single group) or `NativeGuideVisibleGroupDevices` (visible union); the modes are mutually exclusive per device. Legacy `ActiveGuideGroupId` and web preferences cannot enable it. See [stable release plan and validation notes](docs/stable-release-0.4.0.0.md).

## Native apps and program lists

Apps with channel support can browse:

```text
Channels / My Media
└── Live-TV Control Center
    └── Group (selects native guide scope and opens Live TV)
        ├── Native TV guide (retry; original Live TV → TV Guide)
        └── Program list (fallback)
            └── Day
                └── Channel
                    └── Program
                        └── watch live
```

The program-list fallback contains seven local calendar days, channel lists, timing, episode information and descriptions. Day boundaries follow the configured timezone, including daylight-saving changes.

The folder artwork is shared through Jellyfin's normal Primary-image API. The text-free, center-weighted defaults remain recognizable in Wholphin's wide cards and Jellyfin TV's taller cards.

**watch live** starts the current live stream. Selecting a past/future program does not play a recording or catch-up stream.

The stock Fire TV / Android TV client uses browsable folders for this fallback. It does not render the browser timeline inside the native TV app. The browsable folder guide remains independent; users may separately activate the [original native timeline filter](#native-tv-guide-filtering).

Grouped playback uses Jellyfin's Live TV streaming and transcoding. Users can play only channels permitted by their Jellyfin account and, in central mode, the group's access policy.

## Optional playlists

Enable **Also create group playlists** for clients with playlists but no channel interface.

Each visible group is mirrored as **Live-TV: Group name** for its relevant user. Entries reference the plugin's grouped media items; native Live TV channels cannot simply be added as ordinary playlist items.

- Requires the app channel setting.
- Synchronizes shortly after edits, at startup and on a default six-hour schedule.
- Mode/central group/access-policy changes schedule user synchronization.
- Removes obsolete mirrors for deleted or no-longer-visible groups.
- Turning the feature off removes plugin-created mirrors.
- Manual task: **Synchronize Live-TV Control Center playlists**.

Playlist mappings remain per user even when the collection is central. Client playback capabilities still apply; Wholphin is an intended playlist-based entry use case.

## Settings reference

### Administrator settings

Location: **Dashboard → Plugins → Live-TV Control Center**.

| Setting | Default | Effect |
| --- | --- | --- |
| Display name | Automatic | Translated default, or an administrator-defined name shared by all users. |
| Channel access | Disabled | Administrator-only named channel rules and recording attribution, independent of group mode; open the dedicated dialog, preview and save. |
| Group administration | Personal | Choose personal or central ownership; also available in groups-page administration. |
| Copy personal groups | Unchecked | Copy admin personal groups into the central collection without deleting originals. |
| Web integration | Enabled | Inject the independent web page through File Transformation. Restart after changing integration registration settings. |
| Hide original Live TV home entry | Disabled | Hide only the original My Media tile/button in web clients when an accessible groups entry is visible. Reload clients after changing. |
| App channel | Enabled | Offer groups to native apps. It also remains available as a web entry while web integration is enabled. |
| App-guide timezone | Europe/Vienna | Timezone for native EPG lists; examples: Europe/Berlin or UTC. |
| Playlist sync | Disabled | Mirror visible groups as user playlists; requires app channel. |
| Integration status | Read-only | File Transformation and optional Plugin Pages detection/registration status/errors. |
| Central group user policy | All eligible users for a new group | Edit through **Manage groups → User access**. |

Successful server registration does not prove that a client loaded the injected script.

### Personal settings

Location: **Settings** on the groups page. These remain personal in both modes.

| Setting | Default | Effect |
| --- | --- | --- |
| Visible groups | All authorized groups | Hide from the selector/combined scope without deletion or a security-policy change. |
| Default group | All visible groups | Starting group when remembering is disabled. |
| Default view | Timeline guide | Starting Programs/Guide/Channels view when remembering is disabled. |
| Remember last group/view | Enabled | Reopen the last viewing selection; management is not a remembered normal view. |
| EPG zoom | Normal | Compact, normal or large time-axis spacing. |
| Preferred player | This device | Saved automatically by the target selector, independently of display preferences. |

## Data storage and backups

Data is stored in the `users` subdirectory of the plugin's Jellyfin data folder:

```text
<plugin data folder>/
├── users/
│   ├── <user-id-without-hyphens>.json
│   └── administration.json
└── artwork/
    ├── defaults/
    ├── users/<user-id-without-hyphens>/
    └── shared/
```

Per-user files contain personal groups, ordered channel references, artwork revisions, personal preferences, preferred device identity/name and playlist mappings. Uploaded group images are stored under `artwork/users` or `artwork/shared`; `artwork/defaults` contains the embedded standard motifs materialized by the plugin. The central file contains the operating mode, shared groups, group access policies, revisioned channel rules, known source identities and recording assignments. Preserve it along with user files. Channel restrictions also maintain uniquely owned tags and blocked-tag preferences in Jellyfin's database.

This data directory is separate from a versioned binary installation directory. Preserve the complete data folder and Jellyfin-managed plugin configuration when upgrading/moving the server. Stop Jellyfin before restoring a backup to prevent ongoing changes from overwriting restored files.

If a tuner rescan/M3U re-import changes channel IDs, ordinary group references can be matched using stored IDs, names and numbers. With central channel access enabled, source identity takes precedence and ambiguous or missing mappings require administrator review. If a channel cannot be matched, open **Choose channels** and select its replacement.

## Troubleshooting

| Symptom | Action |
| --- | --- |
| Ordinary user cannot find Live-TV Control Center in My Media | Allow the plugin channel under **Users → Access → Channels**, save and sign out/in. Ordinary Live TV access alone is insufficient. Also check personal home/library visibility. |
| Channel cards appear instead of EPG | Select **TV guide** or its direct button. **Channels** is a separate, possibly remembered view. |
| No groups for a user | Personal mode may have no groups for that account. In central mode check group policy and Jellyfin rights; refresh after changes. |
| Native folders appear instead of custom web UI | Check File Transformation and web integration/status, then reload the browser. If `/LiveTvGroups/client.js?version=…` fails in browser developer tools, check the reverse proxy/cache; Plugin Pages alone does not inject the interface. |
| Channels have no programs | Check imported EPG, channel mapping, selected time/date and ordinary Jellyfin Live TV. |
| Saved channel missing | Check user/parental rights, tuner availability and rescan matching; correct unresolved references through channel selection. |
| Channel blocked unexpectedly | Open **Channel access**, preview the affected user and check all applicable rules and Jellyfin permissions. Any denial wins. |
| Missing/ambiguous rule source | Edit the rule and correct the saved reference after a tuner/IPTV rescan. |
| Old recording not restricted | Manually assign its channel in **Channel access**, then preview and save. |
| Playback fails after enabling rules or restarting | Reopen playback to obtain a current authenticated source URL. Check rule preview and logs if native synchronization fails. |
| Fire TV absent from target list | Open Jellyfin in the foreground, use the same account or grant cross-user remote permission, then refresh. Ensure the TV app is connected to your Jellyfin server. |
| Remembered target unavailable | Reopen the TV app and refresh devices. The preference intentionally does not switch to local playback. |
| No stop confirmation on sender change | Check TV connection/internal-player setting. Reopen the TV app and retry. The selected channel starts only after the current player has stopped. |
| Command succeeds but no picture | Check TV/internal player, ordinary playback of the same sender, tuner/transcoding and matching server logs. |
| Fire TV applies the group but no longer jumps to Live TV | Update to 1.3.1.0 or later. With older plugin versions, sign out and back in on the TV once after updating the Android TV app to 0.20; the server log shows "no connected TV session can open Live TV" when the TV has no live connection. |
| Native listing stale | Fully close/reopen or refresh the app. The app may keep a cached group listing. |
| Playlists missing/outdated | Enable app channel/playlist sync, check group access and run the manual synchronization task. |
| Old version after manual installation | Remove duplicate binary installations, use matching DLL/meta.json in the versioned folder and restart. |

For an issue report, include server/plugin/client versions, mode, affected accounts, channel, approximate time, displayed error and relevant log excerpts. State whether phone, TV or both are affected, and whether ordinary Live TV plays the channel.

## Support

If you encounter a problem, open an issue in the [GitHub issue tracker](https://github.com/iEnki/jellyfin-plugin-livetv-control-center/issues). Include the information listed above and remove passwords, access tokens and other private information from logs.

See [CHANGELOG.md](CHANGELOG.md) for release history.

## License

Live-TV Control Center is distributed under the [GNU General Public License v3.0](LICENSE).
