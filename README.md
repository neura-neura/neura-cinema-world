# Neura Cinema World

A ready-to-edit **VRChat Windows PC world with Neura Cinema Player already integrated**: synchronized video, bilingual timed-text subtitles and a local desktop cinema overlay. Based on the MIT USharpVideo example room.

**[Download the complete Unity project](https://github.com/neura-neura/neura-cinema-world/releases/latest)** · **[Reusable player only](https://github.com/neura-neura/neura-cinema-player)**

## Quick start

1. Download `NeuraCinemaWorld-1.1.0-project.zip` from Releases and extract it.
2. Add the extracted folder to Unity Hub / VRChat Creator Companion. Open with **Unity2022.3.22f1** and let the official Package Resolver restore **VRChat Worlds SDK3.10.6**.
3. Open `Assets/NeuraCinema/NeuraCinemaWorld.unity`. The room, screen, player, subtitle controls and fonts are connected.
4. Prepare reachable video and subtitle URLs, then use **VRChat SDK > Build & Test**. Enable **Allow Untrusted URLs** in each viewer's VRChat client when required.
5. To publish your own copy, sign in to the VRChat SDK and upload under your account. The scene deliberately has no original owner's upload blueprint.

You can also import `NeuraCinemaWorld-1.1.0.unitypackage` into an existing compatible Worlds project and open the included world scene. Use the project ZIP for the exact tested project settings. To add only the player to a different world, use the separate player release instead.

## Included features

- Shared video URL, play/pause/seek and lock permissions through USharpVideo.
- Native Topaz Chat RTSPT/RTSP/RTSPU playback routing: paste a viewer URL and AVPro is selected automatically. No extra Topaz Player prefab is required.
- Text subtitles prepared from SRT, ASS/SSA and VTT; multiline bilingual cues and overlapping dialogue.
- Shared subtitle URL, visibility, offset and regional glyph selection; local hide option.
- Embedded **Noto Sans CJK Regular** JP/SC/TC, including Latin accents, with matching caption materials.
- White bottom-centred captions, black outline and soft shadow, without an opaque subtitle box.
- **F11** desktop cinema overlay with subtitles; **Esc** exits. No forced overlay in VR.
- Portable prefab, installer menu and scene validation.
- Optional Python subtitle converter and synthetic bilingual examples.

![Editor preview with Spanish and Chinese test subtitles](Documentation/player-preview.png)

## Topaz Chat live streams

Paste `rtspt://topaz.chat/live/YOUR_PLAYBACK_KEY` into the existing **Video URL** field. Start the broadcast first. The player automatically selects its native AVPro backend; the same room screen, audio controls and F11 desktop view are used. To reconnect, use **Reload** (local reconnect). A later file URL restores the standard Video backend.

Use the playback URL, not the OBS `rtmp://topaz.chat/live` publishing address. Live streams have no DVR pause/seek or guaranteed frame-accurate synchronization between viewers. External timed subtitle files are suspended while live; burn bilingual subtitles into your outgoing OBS video if needed. They become available again when you return to a file.

[Topaz setup and test checklist](Documentation/TOPAZ.md). Windows VRChat playback needs a real-client test; this Mac can verify routing and Udon behavior but cannot decode a live AVPro stream.

## Media and limits

The Unity player does not host or upload videos. Every viewer needs a reachable media URL and a prepared subtitle JSON URL. Your existing Neura Cinema service can provide these, or you can use your own host. [Media preparation](Documentation/MEDIA.md) explains the format and optional converter. No personal server address or tunnel account is baked in.

ASS is converted to plain timed text: karaoke, drawing commands, embedded fonts and original ASS styling are not reproduced. Auto glyph selection cannot distinguish Han-only Japanese from Chinese; select Japanese manually when needed. Fonts cover Noto's supported glyphs, not all Unicode. Use one active player per scene. Windows PC / Built-in pipeline is the tested target; Quest, mobile and other render pipelines are not claimed as supported.

Editor/ClientSim checks are documented in [Validation](Documentation/VALIDATION.md). A two-person test in actual Windows VRChat is still required before relying on network synchronization for an event. Editor verification is not a replacement for that client test.

## Source, releases and licensing

`Assets`, `Packages` and `ProjectSettings` form a Unity project. Generated caches, SDK binaries, credentials and personal media are excluded. Releases provide `.unitypackage` installers and full source-project ZIPs. Use the project ZIP when you want a complete editable project; use the player package when adding it to your own world.

Original Neura Cinema additions: [MIT](LICENSE). USharpVideo, Noto fonts, Unity resources and VRChat tooling retain their own notices: [Third-party notices](THIRD_PARTY_NOTICES.md).

See [Controls](Documentation/CONTROLS.md) and [Installation](Documentation/INSTALL.md).
