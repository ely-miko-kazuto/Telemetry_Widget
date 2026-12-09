# Telemetry_Widget
Local Windows PC telemetry widget in C# (.NET 8 / WPF), inspired by Honkai Impact 3rd.

# HYPERION // OS — Telemetry_Widget ✨

Hey there~ Welcome to **HYPERION // OS** (`Hyperion.Widget`)! It's a sleek, borderless Windows desktop telemetry widget built with **C# (.NET 8 / WPF)** and dressed up in *Honkai Impact 3rd* tactical flair—watching your live system stats locally so nothing slips out into the wild. Pinky promise! ♪

## Features & Bridge Readout
* **Stigmata Sync (CPU Availability):** Displays live CPU availability (`100.0% - CpuUsage`) with a 20-segment `[███░░░]` gauge, refreshed every 2 seconds via a `DispatcherTimer`.
* **Selene Core (System Memory):** Tracks real-time available memory percentage alongside `Available GB / Total GB` using Windows' `GlobalMemoryStatusEx` API.
* **Honkai Corruption (System Stress Index):** Calculates a `0.0–100.0` stress index weighted by CPU load (`65%`) and memory usage (`35%`), shifting the status banner and `CONTAINMENT` (`WORLD SERPENT`) readout across three levels:
  * **Nominal (`< 55`):** `SECTOR SECURE` / `ALL SYSTEMS NOMINAL` (`ACTIVE`)
  * **Elevated (`55–84.9`):** `LOCALIZED HONKAI SURGE` / `WARNING // CONTAINMENT DEGRADED` (`DEGRADED`)
  * **Critical (`>= 85`):** `HERRSCHER SIGNATURE DETECTED` / `CRITICAL // PHASE SHIFT UNSTABLE` (`UNSTABLE`)
* **Reactor Core & Desktop Controls:** Features a `REACTOR CORE` CPU temperature readout (`--.-°C` placeholder for now), click-and-drag window movement from the title bar, an always-on-top pin button (`P`), minimize, and minimize-to-system-tray with a balloon notification.
* **System Tray & Startup Option:** Includes a tray menu with **Open Hyperion OS**, **Run at Windows startup** (managed under `HKCU\SOFTWARE\Microsoft\Windows\CurrentVersion\Run` using the `HyperionOS` value), and **Exit**.

## Project Structure
* `Hyperion.Widget.csproj` — `.NET 8` (`net8.0-windows`) project file with `UseWPF` and `UseWindowsForms` enabled
* `App.xaml` & `App.xaml.cs` — Application entry point with `MainWindow.xaml` as `StartupUri`
* `AssemblyInfo.cs` — WPF theme resource metadata (`ThemeInfo`)
* `MainWindow.xaml` & `MainWindow.xaml.cs` — Tactical window UI, ASCII gauges, 2-second refresh loop, pin/drag/tray logic, and startup toggle
* `TelemetrySnapshot.cs` — Snapshot data model and `TelemetryLevel` enum (`Nominal`, `Elevated`, `Critical`)
* `WindowsTelemetryService.cs` — Local CPU performance counter, `GlobalMemoryStatusEx` memory query, and corruption index logic
* `.gitignore` — Excludes build artifacts (`bin/`, `obj/`) and temporary files
* `LICENSE` — Repository license

## How to Run

### Option 1: Download the Release Build
1. Go to the **Releases** tab on this repository.
2. Download and extract the `.zip` archive.
3. Run `Hyperion.Widget.exe` and enjoy the show~

### Option 2: Build From Source
Requirements: **Windows** and the **.NET 8 SDK**.

```bash
dotnet restore
dotnet run

```

## Friendly Note

This is a fan-inspired personal project and is not affiliated with or endorsed by HoYoverse. Because unsigned builds can trigger Windows SmartScreen on first launch, click **More info** → **Run anyway** if you trust the build.

---

*Local telemetry, crisp gauges, and a bright smile~ ♪*

```

### Quick Tip for Committing It
On GitHub, open `README.md`, click the **pencil icon** to edit, paste the content above, and commit with a playful message like `Give README.md its full spotlight~ ♪`[cite: 3, 4, 8].

```
