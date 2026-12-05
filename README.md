# osu! on Xbox (Dev Mode)

Work in progress: a port of [osu!](https://github.com/ppy/osu) to Xbox Dev Mode, built as a .NET 10 Native AOT UWP app.

**Status:** experimental. It runs on a console in Dev Mode, but input and stability are still being worked on. Not tested on retail mode (and not expected to work there).

## Layout

| Path | What it is |
| --- | --- |
| `uwp-osu/` | The UWP app: entry point, Xbox input handling, settings pages, AOT trimmer root files |
| `osu-aot/` | A patched copy of the osu! source that `uwp-osu` builds against |
| `package-uwp.ps1` | Publishes the app and builds the `.appx` (optionally installs it) |
| `patch_*.ps1` | Scripts that apply the patches to `osu-aot` and the app |
| `gen_*.ps1` | Scripts that generate the trimmer root files and enum dropdown code |
| `run-build22.ps1` | Example of how a build is started |

## Building

Requirements: Windows with the .NET 10 SDK, the Windows 10 SDK (26100) and the Visual Studio C++ build tools (Native AOT needs the linker).

```powershell
.\package-uwp.ps1 -Project uwp-osu -Name UwpOsu -Install -Extra @('-p:XboxPort=true')
```

A full Native AOT build takes roughly 10 to 20 minutes. The package ends up in `uwp-osu\out\UwpOsu.appx`. Install it on the console through Device Portal and set it to "Game".

## Settings added for Xbox

- Settings > Input > Xbox pad: pointer mode, "Menu button pauses"
- Settings > Input > Mouse: separate section and speed for a USB mouse

## Known issues

- USB mouse in pad mode: the console sends no mouse input while its own pointer is off, so hybrid pointer mode is used instead.
- Possible double A press (pad handler plus system pointer press), unconfirmed.

## Licence

`osu-aot/` is derived from ppy/osu and keeps its original licence (see `osu-aot/LICENCE`). osu! assets have their own licence terms, so check the upstream repository before redistributing builds.

## Credits

- **ppy / osu! Team** — Original osu! lazer and osu!framework development.
- **mareczek1113** — Original Xbox UWP port and foundation of this project.
- **ACTX (alan3games)** — Xbox UWP port reconstruction, maintenance, NativeAOT compatibility fixes, Direct3D 11 improvements, XAudio2 integration and Xbox input improvements.
- **Veldrid contributors** — Graphics abstraction layer.
- **Vortice.Windows contributors** — DirectX and XAudio2 bindings.

This is an unofficial community project and is not affiliated with ppy or Microsoft.

All original third-party copyright notices and licenses remain applicable.

---

<div align="center">

# 🎮 osu! Xbox — Development Progress

![Version](https://img.shields.io/badge/Version-V14-ff66aa?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Experimental-orange?style=for-the-badge)
![Platform](https://img.shields.io/badge/Xbox-Series_S%2FX-107C10?style=for-the-badge&logo=xbox)
![Architecture](https://img.shields.io/badge/Architecture-x64-blue?style=for-the-badge)

![DirectX](https://img.shields.io/badge/Graphics-Direct3D_11-purple?style=flat-square)
![Audio](https://img.shields.io/badge/Audio-XAudio2-blue?style=flat-square)
![NativeAOT](https://img.shields.io/badge/Compiler-NativeAOT-512BD4?style=flat-square)

### Bringing osu! lazer to Xbox

**Developed on Android. Built in the cloud. Tested on Xbox.**

</div>

---

## 📊 Development History

| Build | Development progress |
|:---:|:---|
| V1 | Initial UWP package reconstruction |
| V2 | AppContainer compatibility improvements |
| V3 | NativeAOT startup diagnostics |
| V4 | COM interoperability and input configuration |
| V5 | Native graphics interoperability fixes |
| V6 | SwapChain and framebuffer diagnostics |
| V7 | Direct3D 11 initialization improvements |
| V8 | Render resolution and framebuffer fixes |
| V9 | NativeAOT graphics structure improvements |
| V10 | Functional graphical startup |
| V11 | Functional XAudio2 audio, controller and online login |
| V12 | Hybrid cursor and startup beatmap imports |
| V13 | Live imports, JSON compatibility and USB mouse improvements |
| V14 | Online catalogue and beatmap downloads fixed. NativeAOT JSON and HUD improvements. USB mouse and gameplay stability remain unresolved. |

## 🧩 Feature Compatibility

| Feature | Status |
|:---|:---:|
| Application startup | 🟢 Working |
| Direct3D 11 rendering | 🟢 Working |
| XAudio2 audio | 🟢 Initialized |
| Xbox controller | 🟢 Working |
| User authentication | 🟢 Working |
| Online chat | 🟢 Working |
| USB keyboard | 🟡 Testing |
| USB mouse | 🔴 Broken |
| USB mouse clicks | 🔴 Broken |
| Cursor stability | 🔴 Unstable |
| OSZ beatmap imports | 🟢 Working |
| OSK skin imports | ⚪ Untested |
| Live file imports | 🟢 Working |
| Online beatmap catalogue | 🟢 Working |
| Beatmap search | 🟢 Working |
| Direct beatmap downloads | 🟢 Working |
| Gameplay stability | 🔴 Crashing |
| Black screen prevention | 🔴 Unresolved |
| Game modifiers | 🟢 Working |
| Multiplayer | 🟡 Connected / Gameplay untested |
| Official score submission | 🔴 Unavailable |

## 🚀 Development Roadmap

- [x] Reconstruct UWP application
- [x] NativeAOT compilation
- [x] Direct3D 11 rendering
- [x] XAudio2 audio backend
- [x] Xbox controller integration
- [x] Online authentication
- [x] Online chat
- [ ] Stable USB mouse support
- [ ] Stable live beatmap imports
- [ ] Fully functional beatmap catalogue
- [ ] Freeze-free gameplay
- [ ] Multiplayer compatibility testing
- [ ] Performance optimization
- [ ] First stable beta release

## ⚙️ Technical Specifications

| Component | Technology |
|:---|:---|
| Target platform | Xbox Series S/X |
| Application model | UWP |
| Runtime | .NET 10 |
| Architecture | x86-64 |
| Compiler | NativeAOT |
| Graphics API | Direct3D 11 |
| Audio API | XAudio2 |
| Build system | GitHub Actions |

## ⚠️ Experimental Software

V13 introduces experimental fixes that require validation
on physical Xbox hardware.

This project is an unofficial port and is not affiliated
with ppy or the official osu! development team.

---

<div align="center">

### 💻 Port by ACTX

Based in part on the original Xbox UWP port by **mareczek1113**.



</div>


---

## 🚀 V14 — Online Services & Gameplay Improvements

![Version](https://img.shields.io/badge/Version-V14-blue)
![Status](https://img.shields.io/badge/Status-Experimental_Alpha-orange)
![Platform](https://img.shields.io/badge/Platform-Xbox_Series_X%7CS-107C10)

> [!WARNING]
> V14 is an experimental alpha build.
> Not recommended for daily use or competitive gameplay.

### 🆕 Major Improvements

- Fixed the online beatmap catalogue.
- Enabled direct beatmap downloads.
- Improved NativeAOT JSON compatibility.
- Added an explicit JSON cursor converter.
- Fixed several gameplay HUD transformations.
- Improved fatal error diagnostics.
- Preserved live OSZ imports.

### 📊 Compatibility Status

| Feature | Status |
|---|---|
| Direct3D 11 rendering | 🟢 Working |
| XAudio2 initialization | 🟢 Working |
| Account login | 🟢 Working |
| Online chat | 🟢 Working |
| User profiles | 🟢 Working |
| Rankings | 🟢 Working |
| Beatmap catalogue | 🟢 Working |
| Beatmap search | 🟢 Working |
| Direct beatmap downloads | 🟢 Working |
| Live OSZ imports | 🟢 Working |
| Mod selection | 🟢 Working |
| Xbox controller | 🟢 Working |
| Results screen | 🟢 Working |
| USB keyboard | 🟡 Partial |
| OSK skin imports | ⚪ Unverified |
| USB mouse movement | 🔴 Broken |
| USB mouse clicks | 🔴 Broken |
| Cursor stability | 🔴 Broken |
| Complete gameplay | 🔴 Broken |
| Black screen prevention | 🔴 Unresolved |
| In-game audio | ⚪ Unverified |
| Multiplayer gameplay | ⚪ Unverified |
| Official score submission | 🔴 Unavailable |

### 🐛 Known Issues

- USB mouse movement and clicks are not working correctly.
- Cursor flickering and sudden position jumps.
- Possible conflicts between absolute and relative input events.
- Gameplay crashes caused by ArgonHealthDisplayBar.GlowColour.
- Rendering stops after fatal host exceptions.
- NativeAOT MessagePack compatibility issues.
- SQLite metadata cache initialization errors.

### 🎯 V15 Development Roadmap

- [ ] Restore physical USB mouse movement.
- [ ] Restore USB mouse clicks.
- [ ] Eliminate cursor flickering.
- [ ] Prevent sudden cursor position jumps.
- [ ] Fix gameplay HUD exceptions.
- [ ] Prevent black screens and host crashes.
- [ ] Investigate MessagePack compatibility.
- [ ] Verify gameplay audio.
- [ ] Complete a playable beatmap.
- [ ] Preserve online downloads and manual OSZ imports.

### 📈 V14 Hardware Testing

| Result | Tests |
|---|---:|
| 🟢 Passed | 7 |
| 🔴 Failed | 3 |
| ⚪ Not tested | 2 |

**70% of completed tests passed.**

This percentage represents test results,
not overall game stability.

---

<p align="center">
  <b>Port by ACTX</b><br>
  Based in part on the original Xbox UWP port by mareczek1113.
</p>

