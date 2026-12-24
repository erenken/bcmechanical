# B.C. Mechanical contributor guide

The repository is a .NET 11 Blazor WebAssembly static site. Keep application code in
`src/BcMechanical.Web`, tests in `tests/BcMechanical.Tests`, and shared dependencies in
`Directory.Packages.props`. Keep route and static asset paths case-correct for Linux hosting. Do not
add server-only dependencies to the client application.

## Verification

From the repository root, run:

```powershell
dotnet restore BcMechanical.slnx
dotnet build BcMechanical.slnx --configuration Release --no-restore
dotnet test BcMechanical.slnx --configuration Release --no-build
dotnet publish src/BcMechanical.Web/BcMechanical.Web.csproj --configuration Release --no-restore
```

Check the published `wwwroot` output and verify Home, Projects, Our Work and Contact, including image
loading, responsive navigation, phone/email links and static-host deep links. The site relies on an
external Google Fonts stylesheet and embedded map.

## Pull requests

Use a branch named `work/<description>` and target `main`. Dependabot may use its own branches. Summarize
the change, include screenshots for visual updates, and note any new configuration. Keep docs and tests
current. Run `npx --yes markdownlint-cli2@0.25.0 "**/*.md" ".github/**/*.md"` before submitting. Wait
for required checks and resolve review conversations. Leave merges, tags and production releases to the
maintainer and configured automation.
