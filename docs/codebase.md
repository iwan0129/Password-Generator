# Password Generator codebase guide

This guide describes the app architecture, generation flow, project layout, and contributor workflow. The feature overview and quick-start commands are in the [README](../README.md).

## Application at a glance

Password Generator is a Windows desktop app targeting .NET 10. A WPF window hosts the Blazor UI through WebView2. The UI collects options and displays results; the C# generator classes construct character pools and use the platform cryptographic random-number generator.

The solution contains the `Password Generator` desktop app and `Password Generator.Tests`. The app uses `Microsoft.AspNetCore.Components.WebView.WindowsForms` to host its Blazor root component inside a WPF `WindowsFormsHost`.

```mermaid
flowchart LR
    App["App startup"] --> MainWindow["WPF MainWindow"]
    MainWindow --> Blazor["BlazorWebView"]
    Blazor --> Home["Components/Home.razor"]
    Home --> PasswordGenerator["PasswordGenerator"]
    Home --> SerialKeyGenerator["SerialKeyGenerator"]
    Home --> PinCodeGenerator["PinCodeGenerator"]
    PasswordGenerator --> CharacterPool["StringBasedGenerator"]
    SerialKeyGenerator --> CharacterPool
    PinCodeGenerator --> CharacterPool
    CharacterPool --> CryptoRng["RandomNumberGenerator.GetInt32"]
    Home --> Clipboard["navigator.clipboard"]
```

## Repository layout

### `Password Generator`

The WPF desktop host, Blazor UI, generators, and app assets live here.

| Area | Files | Responsibility |
|---|---|---|
| WPF host | `App.xaml`, `App.xaml.cs`, `MainWindow.xaml`, `MainWindow.xaml.cs` | Register WebView services, create the main window, host the Blazor root component, handle native window controls, and manage the tray icon. |
| Blazor UI | `Components/Home.razor`, `Components/_Imports.razor` | Manage password, PIN, and serial-key modes; validate UI ranges; bind options; display output; and request clipboard writes. |
| Generator contract | `Generators/IGenerator.cs` | Define the common string-generation operation. |
| Shared generation | `Generators/StringBasedGenerator.cs` | Filter selected character sets, optionally exclude look-alikes, ensure required categories, avoid repeats, shuffle securely, and handle optional spaces. |
| Password generation | `Generators/PasswordGenerator.cs` | Generate one fixed-length token using the shared character and advanced-option rules. |
| Serial-key generation | `Generators/SerialKeyGenerator.cs` | Generate fixed-size tokens separated by hyphens; advanced constraints apply independently to each group. |
| PIN generation | `Generators/PinCodeGenerator.cs` | Generate digit-only PINs with configurable length and optional unique digits. |
| Web assets | `wwwroot/index.html`, `wwwroot/app.css`, `wwwroot/icon.png` | Provide the WebView host page, responsive dark styling, and in-app icon. |
| App resources | `Resources/PasswordGenerator.ico`, `Resources/PasswordGenerator.png` | Provide the executable/window icon and its artwork. |
| Documentation | `Images/Screenshot.png`, `docs/codebase.md` | Keep a current UI screenshot and document the architecture. |
| Assembly metadata | `Properties/AssemblyInfo.cs` | Expose internal generator types to the test assembly and configure WPF theme resources. |

### `Password Generator.Tests`

The Windows-targeted MSTest project checks password length and character membership, serial-key grouping, and invalid input behavior.

### GitHub workflows

- `.github/workflows/ci.yml` restores, builds, and tests the solution on Windows.
- `.github/workflows/codeql-analysis.yml` runs CodeQL analysis for C#.

## Startup and WebView2 hosting

`App.OnStartup` registers the Windows Forms Blazor WebView services, creates the service provider, and opens `MainWindow`. The window creates `BlazorWebView`, points it at `wwwroot/index.html`, assigns the shared services, and attaches `Home` as the root component. WebView2 data is stored in the user's local application data directory. Closing the window disposes the WebView.

The WPF window owns the custom title bar and starts in a 1200 × 980 normal window sized to keep the main controls visible without vertical scrolling on typical displays. The Blazor workspace fills the available window height so expanding Advanced options does not resize either panel; excess settings content scrolls within the settings panel, with a stable scrollbar gutter to prevent width shifts. Resizing and maximize/restore behavior are handled by WPF `WindowChrome`. Minimizing hides the window while keeping the tray icon available; double-clicking the icon or choosing **Open Password Generator** restores the last non-minimized window state. The app uses a named mutex and activation event to keep one instance per session; a later launch signals the existing instance to restore and activate its window. The tray menu's **Exit** item closes the window and disposes the tray resources.

The advanced-options disclosure reads and writes its open state in WebView2 `localStorage`, so its state is restored on later launches.

## Generation flow

1. `Home` selects password, PIN, or serial-key mode and checks UI limits: passwords are 1–256 characters; PINs are 4–12 digits; serial keys have 1–24 groups of 1–32 characters.
2. The component creates the relevant generator and copies the selected options to it. Password length and PIN length can be set with either a slider or numeric input.
3. `StringBasedGenerator.GenerateToken` collects enabled lowercase, uppercase, digit, and symbol sets. It optionally removes `0`, `O`, `1`, `I`, and `l`, and requires at least one remaining character type.
4. When requested, the shared generator seeds one character from every selected type, fills the remaining positions, and cryptographically shuffles the token. Without that option, selected types are not guaranteed to appear.
5. When repeat avoidance is enabled, the generator removes selected characters from the available pool as it builds a token. The constraint applies to a whole password or independently to each serial-key group.
6. Optional spaces can only replace non-required interior characters; with repeat avoidance, no more than one space is used per token.
7. `PasswordGenerator` creates one token. `SerialKeyGenerator` creates each group as an independent token and inserts hyphens between them. `PinCodeGenerator` uses only the digit set and allows repeated digits by default.
8. Character selection and shuffling use `RandomNumberGenerator.GetInt32`.
9. `Home` displays the result. Clipboard access is separate and occurs only when the user chooses **Copy**.

The UI bounds are usability limits; generator classes also validate positive lengths so callers outside the UI cannot request empty or negative outputs. Incompatible advanced-option and token-size combinations raise an `InvalidOperationException` for the UI to show. Serial-key output length is calculated in a checked expression.

## Generation modes compared

| Behavior | Password | PIN | Serial key |
|---|---|---|---|
| Output shape | A single string with the configured total length. | A digit-only numeric string. | Fixed-size groups separated by hyphens. |
| Configuration | Total length: 1–256 characters, using a slider or numeric input. | Length: 4–12 digits, using a slider or numeric input. | Group count: 1–24; group size: 1–32 characters in the UI. |
| Character choices | Lowercase, uppercase, digits, and symbols. | Digits only; repeated digits are allowed by default. | The same character options and secure selection logic. |
| Spaces | Optional; can occur only between the first and last characters. | Not supported. | Optional; can occur only inside a group, not at group boundaries. |
| Advanced constraints | Optional look-alike exclusion, every selected type, and no repeats. | Optional no-repeats constraint. | Same constraints are applied separately per group. |
| Intended format | A single secret string. | A short numeric code. | A readable or transcribable grouped code; not a license-validation system. |

All modes share the same random source; they differ in character choices, grouping, and controls, not in the underlying source of randomness.

## Build and tests

Use the solution file for restore, build, and tests:

```powershell
dotnet restore "Password Generator.slnx"
dotnet build "Password Generator.slnx" --configuration Release --no-restore
dotnet test "Password Generator.slnx" --configuration Release --no-restore
```

Tests live beside the app in `Password Generator.Tests`. The app grants that test assembly internal access so generator implementation details remain non-public.

The CI workflow runs these project checks on `windows-latest`; CodeQL runs as a separate workflow.
