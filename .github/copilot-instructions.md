# Repository guidance

## Projects and build

- The root solution is `UncodedOne-Second Try With Interfaces-Adding UI.sln`. It contains the core console library/executable and the `GameUI` WinForms project.
- Build the root solution on Windows:
  - `dotnet build "UncodedOne-Second Try With Interfaces-Adding UI.sln"`
- Build the core project directly:
  - `dotnet build "UncodedOne-Second Try With Interfaces/UncodedOne-Second Try With Interfaces.csproj"`
- Run the core console project:
  - `dotnet run --project "UncodedOne-Second Try With Interfaces/UncodedOne-Second Try With Interfaces.csproj"`
- Run the WinForms project from Windows:
  - `dotnet run --project "GameUI/GameUI.csproj"`
- When building Windows-targeted projects from a non-Windows SDK environment, add `-p:EnableWindowsTargeting=true`.
- The core project targets `net7.0`; `GameUI` targets `net7.0-windows`. Both are currently outside their supported framework lifecycle.
- `UserInterface/` is a legacy .NET Framework 4.8 WinForms project and is not included in the root solution.
- There is no test project and no configured lint/format command in the repository.
- To build a specific project, pass that project's `.csproj` to `dotnet build`; there is no repository-specific single-test command because no test runner is present.
- The core project declares `monsterBattles1-2TestTextEdit.csv` for output copying, but that CSV is currently absent. `FileUtilities.LoadMonsterBattle1File()` reads it relative to the process working directory, so restoring or creating it must preserve the Party ID, character, inventory gear, and equipped gear column order.

## Architecture

- `UncodedOne-Second Try With Interfaces/` owns the reusable game model and console entry point.
  - `Character` is the base for `TrueProgrammer`, `Skeleton`, and `UncodedOne`.
  - `Party` contains characters, shared gear inventory, and an `IPlayer`.
  - `Battle` coordinates turn state, party lookup, action submission, and battle completion.
- `IPlayer` separates `HumanPlayer` and `ComputerPlayer`; `ChooseAction` returns an `IAction` for the current character.
- `IAction` implementations in `IAction.cs` perform attacks, do-nothing actions, gear equipping, and gear-based attacks.
- `IAttack` implementations define standard and gear attacks. `AttackData` supplies randomized damage for each attack.
- `Gear` and its `Sword`/`Dagger` implementations expose gear-based attacks.
- `GameUI/` is the active WinForms presentation project. It constructs `Party`, `IPlayer`, and `Battle` objects in `Program.cs`, subscribes to battle events, and updates controls in `GameUI.cs`; generated control declarations and designer wiring live in `GameUI.Designer.cs`.
- `ButtonActionType` maps the four primary UI buttons to battle action categories.

## Repository conventions

- Implement behavior through the existing abstractions:
  - Add a character by deriving from `Character` and implementing its abstract HP, attack, and name members.
  - Add an attack by implementing `IAttack`.
  - Add gear by deriving from `Gear`.
  - Add an action by implementing `IAction` with `PerformAction(Battle, Character)`.
- `Character.EquippedGear` belongs to the character; `Party.GearCollection` is shared party inventory. Use `Battle.GetPartyFor(character)` when moving gear between them.
- Use `Battle.GetEnemyPartyFor(character)` for target-party operations. Existing attack code targets the enemy party's first living character.
- Prefer `Battle` as the source of truth for the current turn and party state. Update `CurrentCharacter`, `IsTurn`, and turn advancement through `Battle` methods/events rather than duplicating turn logic in UI handlers.
- UI button handlers should perform or start the selected action and then call `Battle.SubmitPlayerAction(...)` so the battle advances its turn consistently.
- Battle-to-UI communication uses events: `CharacterTurnChanged` and `ButtonClicked` are the main battle events. The WinForms form should subscribe in its constructor and unsubscribe in `UnsubscribeBattle()` before replacement/disposal to avoid event leaks.
- Preserve event and nullable-warning patterns carefully; the codebase is under nullable-analysis migration and has existing warnings.
- Do not edit `*.Designer.cs` manually for control layout changes; use the WinForms designer and keep the corresponding partial class in `*.cs`.
- The `.vscode` folder contains separate console and solution tasks/launch settings. Use paths relative to the selected workspace folder: the console project's folder configuration differs from the root solution configuration.
