# AGENTS

Guidance for coding agents working on GameScout.

## Orientation
- Read `HANDOFF.md` first, then `RULES.md`, `ARCHITECTURE.md` and `STRUCTURE.md`.
- CodePrint is the baseline for conventions; find the `CodePrint` repository by name.
- This is a WPF (.NET 10) Windows tray app with a platform-neutral `Core`. Keep `Core` free of any
  WPF/WinForms/registry dependency.

## Verification baseline
Run before committing:
1. `dotnet build GameScout.slnx -c Release`
2. `dotnet test GameScout.slnx -c Release`

Both must be clean (0 warnings; warnings are errors) and green (all tests pass).
`tests/GameScout.App.Tests` runs only on Windows; elsewhere run
`dotnet test tests/GameScout.Core.Tests/GameScout.Core.Tests.csproj -c Release`.
Restore needs a `read:packages` token for dotnetlib's feed (see `CONTRIBUTING.md`).

## Conventions
- Follow `RULES.md`: MVVM boundaries, semantic theme keys (light + dark), one class per file,
  nullable enabled, `sealed` by default, XML docs on public APIs.
- New giveaway sources implement `IGiveawaySource`, depend on `IHttpTextClient`, expose a pure
  `static Parse(string)` and add a fixture-backed test under `tests/.../Sources/`.
- Windows-only code stays in `GameScout.App`.
- Tray, theming, dialogs and settings page controls come from `DotNetLib.Tray`; do not add local copies.
- Record a hard-won bug in `docs/pitfalls.md` in the same commit as the fix.

## Documentation discipline
- Append meaningful work to `WORKLOG.md`.
- Keep `TODO.md` to actionable next slices.
- Update `INTENT.md` at session close with current intent + next steps.
