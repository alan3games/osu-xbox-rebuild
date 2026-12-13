<div align="center">

# 🎮 ACTX | Xbox Rhythm Game Port

**Unofficial osu! lazer port for Xbox Series X|S · Developer Mode**

![Version](https://img.shields.io/badge/Version-V22_Preview_2-f06292?style=for-the-badge)
![Platform](https://img.shields.io/badge/Xbox-Series_X%7CS-107C10?style=for-the-badge&logo=xbox)
![Status](https://img.shields.io/badge/Status-Experimental-orange?style=for-the-badge)
![Architecture](https://img.shields.io/badge/Architecture-x64-blue?style=for-the-badge)

![Graphics](https://img.shields.io/badge/Graphics-Direct3D_11-purple)
![Audio](https://img.shields.io/badge/Audio-XAudio2-blue)
![Runtime](https://img.shields.io/badge/Runtime-.NET_10_NativeAOT-512BD4)

**Developed on Android. Built in the cloud. Tested on Xbox.**

[Releases](https://github.com/alan3games/osu-xbox-rebuild/releases) · [Successful build](https://github.com/alan3games/osu-xbox-rebuild/actions/runs/49160509975) · [V22 source](https://github.com/alan3games/osu-xbox-rebuild/tree/v22-recovery)

</div>

---

## ✨ V22 Preview 2 — USB Mouse Milestone

13 December 2026 · APPX version **1.0.22.0**

For the first time in the V22 test series, the maintainer reports that physical USB mouse movement, clicks and scrolling work in the Experimental edition **while the system cursor is visible**. This is a preview, not a stable release or a completed regression test.

### 📦 Choose your edition

| | Controller | Experimental |
|---|---|---|
| Intended input | Xbox controller | USB mouse and keyboard testing |
| Input routing | Existing controller backend | CoreWindow + MouseDevice fallback in auto mode |
| Native GameInput | Existing opt-in diagnostics | Dedicated experimental polling route |
| ACTX monitor | F10 | F10 |
| Cursor test | — | F8 |
| LocalState | Independent | Independent |
| Build | x64 APPX | x64 APPX |

Both editions use the same NativeAOT game base and the maintainer's own development signing certificate. They are unofficial applications, not Microsoft or ppy products.

### 🆕 Improvements

- Separate Controller and Experimental packages, with distinct application data.
- Experimental absolute pointer movement via CoreWindow and relative fallback via MouseDevice.
- Reduced duplicate movement routing while absolute events are arriving.
- Experimental GameInput route connected to the game bridge for movement, buttons and wheel; physical validation is still pending.
- F8 cursor visibility comparison; F10 ACTX diagnostics retained.
- Mouse event logging with bounded log rotation.
- Successful x64 NativeAOT compilation, APPX signing and CI signature verification of both packages.

### 📊 Hardware compatibility

| Feature | Current evidence |
|---|---|
| D3D11 rendering / XAudio2 | Previously working; extended V22 testing pending |
| Controller | Existing input retained; Preview 2 regression test pending |
| USB keyboard / F10 | Previously reported working |
| USB mouse movement, buttons, wheel | ✅ Maintainer reports working in Experimental with visible system cursor |
| Hidden system cursor | ⚠️ Click coordinates remain at the last visible position |
| Exclusive GameInput route | 🧪 Implemented; hardware results pending |
| Music, beatmap imports, solo gameplay | Previously working or partially working; extended testing pending |
| Online authentication, catalogue, downloads | Previously reported working; regression test pending |
| Multiplayer, spectating, official score submission | Not validated or unresolved |
| Long-session audio and memory stability | Testing required |

> [!WARNING]
> Keep the system cursor visible in Experimental. Hiding it with F8 may freeze click coordinates. Use F8 again to restore the visible cursor. No conclusion has been reached about which individual configuration change enabled physical mouse input.

## 📥 Installation — Xbox Developer Mode only

1. Download the desired edition from the [build artifacts](https://github.com/alan3games/osu-xbox-rebuild/actions/runs/49160509975) or the Releases page when a public release is available. The existing Actions artifacts require GitHub sign-in and expire.
2. Extract the ZIP. Keep the APPX and its matching `OsuXboxDev.cer` together.
3. Back up the existing game's LocalState, especially beatmaps and settings.
4. Open Xbox Device Portal from Dev Home and deploy the x64 APPX using the development certificate from the same build where required. Install only packages obtained from a trusted source; satisfy any dependency requirements reported by Device Portal.
5. Set the installed application type to **Game** in Dev Home, then launch it. App Mode has a smaller memory allowance.
6. In Experimental, leave the default pointer mode at `auto` and keep the system cursor visible.

Changing the package identity creates a separate LocalState directory. It does not automatically migrate imported beatmaps or settings.

### Import beatmaps

In Xbox Device Portal, open File Explorer → LocalAppData → the installed edition → LocalState → Import. Copy your own `.osz` files there. Keep backups when upgrading.

### 🛠 Diagnostics

- **F10:** toggle the ACTX performance and input monitor.
- **F8 (Experimental):** toggle system cursor visibility for comparison.
- `mouse-diagnostics.log`: sampled UWP pointer events.
- `status.txt`, `boot.log`: runtime and startup diagnostics.
- `native-mouse.log`: native route results when testing the exclusive `usb-raw-native` pointer mode.

Do not post logs containing personal information, account credentials or tokens.

## ⚙️ Build and source

The release source is on [v22-recovery](https://github.com/alan3games/osu-xbox-rebuild/tree/v22-recovery), not necessarily the default branch. The tested source commit is [5982aa5](https://github.com/alan3games/osu-xbox-rebuild/commit/5982aa549da77465ead1df7229629790f32b2ed3). Build run: [49160509975](https://github.com/alan3games/osu-xbox-rebuild/actions/runs/49160509975).

Windows SDK, .NET 10, MSBuild and Visual Studio C++ build tools are required. The GitHub Actions workflow `package-xbox.yml` uses `package-xbox-ci.ps1` to publish, package, sign and verify both x64 editions.

## 🗺 Roadmap

- [x] NativeAOT, Direct3D 11, XAudio2 and Xbox controller integration
- [x] Dual-edition APPX packaging and signature verification
- [x] USB mouse milestone with visible system cursor (Experimental)
- [ ] Resolve hidden cursor click coordinates
- [ ] Validate exclusive GameInput on hardware
- [ ] Regression-test Controller, online features and long gameplay sessions
- [ ] Stabilize audio, memory, multiplayer and release readiness

## 🤝 Credits & licences

- **ppy / osu! team** — [original game](https://github.com/ppy/osu) and framework.
- **mareczek1113** — [original Xbox UWP port](https://github.com/mareczek1113/osu-xbox).
- **ACTX (alan3games)** — reconstruction, Xbox compatibility, graphics/audio integration, input and maintenance.
- **Veldrid, Vortice.Windows and other upstream contributors** — graphics, audio and dependencies.

The upstream game code retains its [MIT licence](https://github.com/ppy/osu/blob/master/LICENCE). [Game resources](https://github.com/ppy/osu-resources) have separate terms, generally CC BY-NC 4.0, with exceptions. Fonts, other third-party assets, copyright notices and trademarks retain their original terms; redistribution and branding must comply with those terms. No affiliation with or endorsement by Microsoft or ppy is claimed.

---

<div align="center">

**ACTX · Xbox Series X|S · Developer Mode**

Community development preview — not a retail Xbox release.

</div>

## 📚 Earlier development notes

[Previous README and historical compatibility notes](https://github.com/alan3games/osu-xbox-rebuild/blob/5982aa549da77465ead1df7229629790f32b2ed3/README.md).
