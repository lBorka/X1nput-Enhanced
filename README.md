<div align="center">

<br/>

# X1nput Enhanced

**Tunable Xbox Impulse Trigger feedback for PC single-player games.**

Windows 10 / 11 (x64) &nbsp;·&nbsp; .NET Framework 4.8 &nbsp;·&nbsp; MIT License &nbsp;·&nbsp; Built on [araghon007/X1nput](https://github.com/araghon007/X1nput)

<p>
  <b>English</b> &nbsp;·&nbsp; <a href="README_ZH.md">简体中文</a>
  &nbsp;&nbsp;&nbsp;|&nbsp;&nbsp;&nbsp;
  <a href="../../releases/latest">Download Latest Release</a> &nbsp;·&nbsp; <a href="#getting-started">Getting Started</a> &nbsp;·&nbsp; <a href="#building-from-source">Build from Source</a>
</p>

<br/>

<img src="docs/en-triggers.png" alt="X1nput Enhanced — Live Trigger Response Curve and Per-Game Presets" width="920"/>

<br/>

</div>

## Overview

Most PC ports only drive the two main grip motors on an Xbox controller, leaving the dedicated left and right **Impulse Trigger** motors silent.

**X1nput Enhanced** pairs the proven **X1nput v3.2** injection core with a redesigned desktop interface built for clarity, tactile precision, and everyday reliability.

<br/>

### Designed Around Feel

- **Live Trigger Response Curve**  
  Shape how trigger travel maps to motor output in real time. Logarithmic sliders let you dial in snappy single-shot recoil or smooth progressive tension for bows, brakes, and throttle—with live readouts at half and full press.

- **Per-Game Presets**  
  Start from the balanced `Default` profile and save dedicated presets for each game in your library. Switching presets updates vibration tuning without touching your controller hardware settings.

- **One Calm Window**  
  Move effortlessly between **Injection**, **Triggers**, and **Devices** in a single resizable window, complete with instant **English / 中文** switching and unobtrusive inline status feedback.

- **Engineered for Reliability**  
  Fixes the upstream hot-reload race condition, prevents motor byte wrap-around above `1.0`, closes leaked handles cleanly, enables decimal tuning for grip motors, and supports Unicode preset names.

<br/>

## Interface

<table>
  <tr>
    <td align="center" width="50%">
      <img src="docs/en-injection.png" alt="X1nput Enhanced — Injection View"/>
      <br/>
      <sub><b>Injection</b> — Automatic XInput process scan, one-click inject, unload, and hot reload</sub>
    </td>
    <td align="center" width="50%">
      <img src="docs/en-devices.png" alt="X1nput Enhanced — Devices View"/>
      <br/>
      <sub><b>Devices</b> — Inspect connected Xbox HID controllers and send a quick trigger test pulse</sub>
    </td>
  </tr>
</table>

<br/>

## Getting Started

1. **Connect via USB or Xbox Wireless Adapter**  
   Use an official Xbox controller or Xbox-licensed controller equipped with impulse trigger motors. Avoid Bluetooth—Windows drops trigger rumble packets over standard Bluetooth connections.
2. **Extract to an ASCII Folder Path**  
   Unpack `X1nput-v3.2.1-x64.zip` into a folder without non-ASCII characters (for example, `C:\Tools\X1nput`).
3. **Disable Steam Input**  
   In Steam, right-click your game → **Properties → Controller** → select **Disable Steam Input** so the game communicates directly through native XInput.
4. **Launch and Inject**  
   Start your game, run `X1nputConfigurator.exe` as **Administrator**, select the game process under **Injection**, and click **Inject**.

To fine-tune feel mid-game, adjust sliders under **Triggers**, click **Save Preset**, then return to **Injection** and click **Reload**—no game restart required.

<br/>

## Tuning Reference

| Genre | Left Trigger (`LT`) | Right Trigger (`RT`) | Grip Motors | Feel |
| --- | --- | --- | --- | --- |
| **Third-Person Shooters** | `0.40` · Curve `25.0` · Average Both | `1.00` · Curve `5.0` · Higher of Both | `0.85` / `0.85` | Crisp recoil on every tap while keeping steady aim comfortable |
| **Open-World Action** | `0.60` · Curve `20.0` · Average Both | `1.00` · Curve `8.0` · Higher of Both | `1.00` / `1.00` | Punchy weapon kick balanced with full environmental rumble |
| **Racing & Driving** | `0.80` · Curve `12.0` · Left Motor | `0.90` · Curve `12.0` · Right Motor | `1.00` / `1.00` | Progressive brake and throttle feedback that builds with pedal travel |

<br/>

## Safety & Transparency

- **Single-Player Only** — X1nput works by loading `X1nput64.dll` / `X1nput.dll` into the running game process. Never use it in online multiplayer modes protected by anti-cheat software.
- **Non-Destructive** — Game files are never modified. Clicking **Unload** or closing the game restores default behavior immediately.
- **Antivirus Notice** — Process injection (`CreateRemoteThread`) can trigger heuristic warnings in Windows Defender or third-party security tools. Every line of source code is open for inspection and local compilation below.

<br/>

## Building from Source

No Visual Studio installation is required to build the configurator. Compile directly using the 64-bit `.NET Framework 4.8` MSBuild included with Windows 10 and Windows 11:

```powershell
& "C:\Windows\Microsoft.NET\Framework64\v4.0.30319\MSBuild.exe" `
  "X1nputConfigurator\X1nputConfigurator.csproj" `
  /p:Configuration=Release /t:Rebuild
```

Place the compiled `X1nputConfigurator\bin\Release\X1nputConfigurator.exe` alongside `X1nput.dll`, `X1nput64.dll`, `X1nputConfigurator.exe.config`, and `X1nput.ini`.

<br/>

## Credits & License

- Core injection DLLs and original concept by [araghon007/X1nput](https://github.com/araghon007/X1nput) (v3.2).
- Released under the [MIT License](LICENSE).
