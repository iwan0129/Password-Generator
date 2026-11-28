# Password Generator

<p align="center">
  <img src="Password%20Generator/Resources/PasswordGenerator.png" alt="Password Generator icon" width="144">
</p>

<p align="center">
  <strong>Secure password, PIN, and serial-key generation for Windows</strong><br>
  Create configurable credentials with a native WPF shell and a Blazor interface hosted in WebView2.
</p>

<p align="center">
  <a href="https://github.com/iwan0129/Password-Generator/actions/workflows/ci.yml">
    <img src="https://github.com/iwan0129/Password-Generator/actions/workflows/ci.yml/badge.svg?branch=master" alt="CI">
  </a>
  &nbsp; Windows 10 1809+ &nbsp; .NET 10
</p>

Password Generator creates values on the local device using the operating system's cryptographic random-number generator. Generated values are not saved or sent by the app; copying a value is an explicit action.

---

## Contents

- [Quick start](#quick-start)
- [App preview](#app-preview)
- [Features](#features)
- [Generation modes compared](#generation-modes-compared)
- [Architecture](#architecture)
- [Solution structure](#solution-structure)
- [Requirements and dependencies](#requirements-and-dependencies)
- [Configuration](#configuration)
- [Build and run](#build-and-run)
- [Tests and continuous integration](#tests-and-continuous-integration)
- [Security notes](#security-notes)
- [Current limitations](#current-limitations)
- [Codebase guide](#codebase-guide)

## Quick start

You need Windows 10 version 1809 or later, the .NET 10 SDK, and the Microsoft Edge WebView2 Runtime.

From the repository root, restore and run the app:

```powershell
dotnet restore "Password Generator.slnx"
dotnet run --project "Password Generator\Password Generator.csproj"
```

The app opens in a 1200 × 980 normal window, with the main controls visible without vertical scrolling on typical displays. Use the title-bar control to maximize it when needed.

## App preview

<p align="center">
  <img src="Images/Screenshot.png" alt="Password Generator showing a generated password, readable character options, and expanded advanced settings" width="1000">
</p>

## Features

- Generate passwords from 1 to 256 characters.
- Generate 4–12 digit PINs, with repeated digits allowed by default.
- Generate serial keys with 1–24 groups and 1–32 characters per group.
- Adjust password and PIN length with a slider or enter an exact number.
- Select lowercase letters, uppercase letters, digits, symbols, and optional internal spaces.
- Exclude look-alike characters such as `0`, `O`, `1`, `I`, and `l`.
- Require every selected character type in each password or serial-key group.
- Disable repeated characters within each password or serial-key group.
- Copy a generated value to the system clipboard.
- Choose recommended character types with one action.
- Minimize the window to the system tray; double-click the tray icon or choose **Open Password Generator** to restore it. Launching the app again brings the existing instance forward instead of opening a duplicate.
- Remember whether the advanced options section is open between launches.
- Use a custom dark title bar, a generated app icon, and a responsive Blazor interface.

Spaces are only placed between characters, never at the beginning or end. Serial-key groups are separated with hyphens. Advanced options are off by default; when enabled, the app reports if the selected length cannot satisfy them.

## Generation modes compared

| | Password | PIN code | Serial key |
|---|---|---|---|
| Format | One continuous string. | Digits only (`0–9`). | Groups separated by hyphens, such as `XXXXX-XXXXX`. |
| Length controls | Set 1–256 characters with a slider or numeric input. | Set 4–12 digits with a slider or numeric input. | Set 1–24 groups and 1–32 characters per group. |
| Repeated characters | Allowed by default; can be disabled. | Repeated digits are allowed by default; can be disabled. | Allowed by default; can be disabled within each group. |
| Other options | Exclude look-alikes, require all selected types, and optionally add spaces. | No character-type choices; optional unique digits. | Exclude look-alikes, require all selected types, and optionally add spaces. |
| Typical use | A password or other secret value entered as one string. | A short numeric code. | A code that benefits from visual grouping when read or transcribed. |

All modes use cryptographic randomness. Serial-key mode only changes grouping and display format; it does not issue, validate, or activate software licenses.

## Architecture

The WPF application hosts a Blazor WebView2 component. Generation runs in C#; the browser UI handles configuration and optional clipboard access.

```mermaid
flowchart LR
    User --> Window["WPF MainWindow"]
    Window --> WebView["BlazorWebView / WebView2"]
    WebView --> Home["Blazor Home component"]
    Home --> Password["PasswordGenerator"]
    Home --> Serial["SerialKeyGenerator"]
    Home --> Pin["PinCodeGenerator"]
    Password --> RNG["RandomNumberGenerator"]
    Serial --> RNG
    Pin --> RNG
    Home --> Clipboard["WebView clipboard API"]
```

## Solution structure

| Area | Files | Responsibility |
|---|---|---|
| WPF host | `Password Generator/App.xaml`, `MainWindow.xaml`, and their code-behind files | Register WebView services, host the Blazor component, provide the native window and title bar, and manage the system tray icon. |
| Blazor UI | `Password Generator/Components/Home.razor` | Select a generator, validate options, display generated values, and copy values on request. |
| Generators | `Password Generator/Generators/` | Build character pools, generate passwords and serial keys, and enforce core input requirements. |
| Web assets | `Password Generator/wwwroot/` | Provide the WebView host page, styling, and in-app icon. |
| App resources | `Password Generator/Resources/` | Supply the Windows executable/window icon and its PNG artwork. |
| Documentation | `Images/Screenshot.png`, `docs/codebase.md` | Show the current app interface and describe its architecture. |
| Tests | `Password Generator.Tests/` | Verify generator output, formatting, and invalid input handling. |
| CI | `.github/workflows/ci.yml`, `.github/workflows/codeql-analysis.yml` | Build and test on Windows; analyze C# with CodeQL. |
| Solution | `Password Generator.slnx` | Include the desktop app and test project. |

## Requirements and dependencies

- Windows 10 version 1809 or later.
- .NET 10 SDK and Windows Desktop runtime.
- Microsoft Edge WebView2 Runtime.
- `Microsoft.AspNetCore.Components.WebView.WindowsForms` hosts Blazor in the WPF window.
- `MSTest.Sdk` provides the Windows-targeted unit test runner.

## Configuration

Password and serial-key lengths are configured in the app. No generator settings or generated values are persisted. WebView2 stores its runtime data under `%LOCALAPPDATA%\Password Generator\WebView2`.

The UI limits passwords to 1–256 characters and serial keys to 1–24 groups of 1–32 characters. The generator classes independently reject invalid non-positive lengths and configurations with no enabled character type.

## Build and run

From the repository root:

```powershell
dotnet restore "Password Generator.slnx"
dotnet build "Password Generator.slnx" --configuration Release --no-restore
dotnet run --project "Password Generator\Password Generator.csproj"
```

Open `Password Generator.slnx` in Visual Studio 2022 or newer to work with the solution.

## Tests and continuous integration

Run the unit tests with:

```powershell
dotnet test "Password Generator.slnx" --configuration Release
```

The Windows CI workflow restores, builds, and tests the solution on pushes to `master` and pull requests. CodeQL separately analyzes the C# project.

## Security notes

- Character selection uses `RandomNumberGenerator.GetInt32`, not `System.Random`.
- Enabled character sets form one combined pool. Generation does not guarantee that every enabled set appears in each result.
- Values remain in the local app unless the user explicitly copies one to the system clipboard.
- Clipboard access is provided by WebView2 and may be unavailable in some environments; the generated value remains selectable for manual copying.

## Current limitations

- Character-type and length preferences reset when the app closes.
- There is no password-strength estimate or persistent password history.

## Codebase guide

For the UI host, generation flow, project layout, and test guidance, see the [codebase guide](docs/codebase.md).
