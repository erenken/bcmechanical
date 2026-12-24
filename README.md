# B.C. Mechanical

B.C. Mechanical’s site is a .NET 11 Blazor WebAssembly application designed for static hosting. It presents
the company’s mechanical contracting services, regional project portfolio, field-work gallery and contact
details for Michigan and Indiana.

## Requirements

- .NET 11 SDK (the repository pins the 11.0 feature band in `global.json`)
- Internet access for the Google Fonts stylesheet and embedded Google map

## Build and run

From this directory, restore and run the solution:

```powershell
dotnet restore BcMechanical.slnx
dotnet run --project src/BcMechanical.Web/BcMechanical.Web.csproj
```

Build and run the unit tests with:

```powershell
dotnet build BcMechanical.slnx --configuration Release
dotnet test BcMechanical.slnx --configuration Release
```

Publish the static site with:

```powershell
dotnet publish src/BcMechanical.Web/BcMechanical.Web.csproj --configuration Release
```

The deployable files are in `src/BcMechanical.Web/bin/Release/net11.0/publish/wwwroot`. Deep links use
`wwwroot/staticwebapp.config.json`, so the site can be hosted on Azure Static Web Apps or another static
host configured to serve `index.html` for application routes.

## Project layout

- `src/BcMechanical.Web/` — Blazor WebAssembly application and static assets.
- `tests/BcMechanical.Tests/` — MSTest unit tests; NSubstitute is used for test doubles.
- `BcMechanical.slnx` — solution containing the application and test projects.
- `images/` — original source photography; the app serves its copied assets from
  `wwwroot/images/`.

## Contributor checks

Read [AGENT.md](AGENT.md) for branch policy and validation expectations. Keep package versions in
`Directory.Packages.props`, shared compiler settings in `Directory.Build.props`, and update tests when
project selection or display behavior changes.
