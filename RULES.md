# RULES

Engineering rules for GameScout. The baseline is CodePrint (`RULES.md` there); this file adds what is
specific to GameScout.

## Architecture
- Dependency direction: `App -> Core`. Never the reverse.
- `GameScout.Core` stays platform-neutral (`net10.0`, no WPF/WinForms). All Windows-specific
  code (UI, tray, registry) lives in `GameScout.App`.
- Giveaway sources depend on `IHttpTextClient`, never on a concrete `HttpClient`, so they stay
  unit-testable without the network.

## Shared libraries
- Check `dotnetlib` before writing a WPF primitive, theme token, MVVM helper or updater. The tray
  icon, menu, theming, dialogs, single instance and the settings page come from `DotNetLib.Tray`;
  MVVM helpers and release discovery from `DotNetLib.Core`.
- Settings follow CodePrint's settings page standard: one scrolling page, no Save button, one card
  per section, standard section order.

## MVVM boundaries
- Code-behind is for view wiring only (InitializeComponent, DataContext, window show/hide).
- Domain and parsing logic belong in `Core`.
- View state + commands live in view-models using `ObservableObject` and `RelayCommand`.

## Sources
- An `IGiveawaySource` must not throw for expected "nothing found" cases; return an empty list.
- Parsing must be exposed as a pure `static Parse(string json)` method so it can be tested against a
  fixed sample with no network access.
- Network failures are handled by the aggregator (recorded as a per-source error), not by crashing.

## Theming
- Every UI surface uses **semantic resource keys** via `DynamicResource`, never hard-coded colors:
  the kit's `Tray.*` brushes, plus GameScout's own keys in `Themes/Extras.*.xaml`.
- System, Light and Dark switch at runtime. Both extras files define the same keys.

## Updates
- Never run a downloaded installer without a matching `.sha256` from the same release.
- A `-dev` build checks for updates but never installs a release over itself.

## Coding standards
- Nullable reference types enabled; warnings treated as errors.
- Prefer `sealed` classes; one class per file; file name == type name.
- Public APIs carry XML summaries.
- No static mutable state without a documented reason.

## Testing
- Every production layer in `Core` has test coverage. `GameScout.App.Tests` opens every window in
  light and dark (Windows only); never create the app's own `App` class in a test.
- Tests are deterministic: no real time, network, or environment coupling (inject `TimeProvider`
  and `IHttpTextClient`; parse fixtures from `Samples/`).
- Test names follow `Method_Condition_ExpectedResult`.

## CI
- CI enforces: format check, restore, build, test. Do not suppress warnings to pass a build.
- Restore needs the `DOTNETLIB_PACKAGES_TOKEN` secret for dotnetlib's package feed.

## Documentation
- Keep `README.md`, `STRUCTURE.md`, `HANDOFF.md` aligned with real behavior.
- Record pitfalls in `docs/pitfalls.md` in the same commit as the fix.
- Append delivered work to `WORKLOG.md`; keep `TODO.md` to actionable next slices; refresh
  `INTENT.md` at session close.
