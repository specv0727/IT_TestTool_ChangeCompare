# RuleSense (Sprint 1)

RuleSense is a local-first, cross-platform desktop utility (Avalonia + .NET 8) for firewall-rule review and safe, opt-in repair workflows.

## GitHub-ready repository notes
- Uses plain SDK-style .csproj projects and a single `RuleSense.sln` for Visual Studio and CLI.
- Includes `.editorconfig`, `.gitignore`, sample assets, and a basic GitHub Actions build workflow.
- No paid services; no cloud backend dependencies.

## Prerequisites
- Visual Studio 2022 (17.8+) with:
  - `.NET desktop development`
  - `.NET Multi-platform App UI development`
- .NET 8 SDK

## Solution layout
- `src/Rules.Core`
- `src/Rules.Windows`
- `src/Rules.Mac`
- `src/Rules.Linux`
- `src/Actions.Core`
- `src/Actions.Windows`
- `src/Actions.Mac`
- `src/Actions.Linux`
- `src/Reporting`
- `src/Licensing`
- `src/DesktopApp`
- `src/LicenseTool`
- `tests/Rules.Tests`

## Visual Studio build steps
1. Clone repo and open `RuleSense.sln`.
2. Set `DesktopApp` as startup project.
3. Build solution (`Build > Build Solution`).
4. Run (`F5`) and open tabs: Analyze, Repair, Export, Settings.

## Packaging commands
### Windows (single-file)
```bash
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r win-x64 -p:PublishSingleFile=true -p:SelfContained=true -p:IncludeNativeLibrariesForSelfExtract=true -o publish/win-x64
```

### macOS (unsigned)
```bash
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r osx-x64 -p:PublishSingleFile=true -p:SelfContained=true -o publish/osx-x64
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r osx-arm64 -p:PublishSingleFile=true -p:SelfContained=true -o publish/osx-arm64
```

Gatekeeper note: end users can **Control-click → Open** on first launch for unsigned builds.

### Linux
```bash
dotnet publish src/DesktopApp/DesktopApp.csproj -c Release -r linux-x64 -p:PublishSingleFile=true -p:SelfContained=true -o publish/linux-x64
```

## Sprint 1 coverage
- Solution + project scaffolding
- Windows CSV analyzer checks: duplicate, shadowed, overly broad
- Markdown/HTML export
- Avalonia UI skeleton
- Licensing verification scaffold (stub)
- Local/URL `version.json` update check
