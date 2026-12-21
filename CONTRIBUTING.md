# Contributing

## Local verification

Run from the repository root. Warnings are errors.

```powershell
dotnet format GameScout.slnx --verify-no-changes --severity warn
```

```powershell
dotnet build GameScout.slnx -c Release
```

```powershell
dotnet test GameScout.slnx -c Release
```

`tests/GameScout.App.Tests` opens real windows and runs only on Windows. On Linux, run
`dotnet test tests/GameScout.Core.Tests/GameScout.Core.Tests.csproj -c Release`.

On the owner's PC, run CI through Kiln first (`kiln run .kiln/workflows/ci.yml --repo .`). Its
container needs the dotnetlib token once: `kiln secret set DOTNETLIB_PACKAGES_TOKEN`.

Restore needs credentials for dotnetlib's package feed: see "Getting `dotnetlib` packages" in
CodePrint's `docs/ui-and-shared-libraries.md`, or the root README of dotnetlib.

To try the app without touching your real settings:

```powershell
dotnet run --project src/GameScout.App -- --settings $env:TEMP\gamescout-test\settings.json
```

## Change shape

- Keep each commit to one coherent behavior or repository change.
- Use Conventional Commits: `type(optional-scope): imperative summary`.
- Keep required tests and documentation with the behavior they protect.
- Do not commit generated builds, secrets, signing files, local SDK paths, or device identifiers.
- A bug that took longer to find than to fix gets an entry in [docs/pitfalls.md](docs/pitfalls.md).

## Pull requests

State the outcome, verification, screenshots for UI work, data/migration impact, and rollback or
recovery for risky delivery changes.
