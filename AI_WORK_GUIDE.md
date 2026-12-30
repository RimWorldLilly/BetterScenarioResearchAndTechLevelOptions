# AI_WORK_GUIDE.md

## Project

- Mod: Better Scenario Research and Tech Level Options (Continued)
- PackageId: `Lilly.BetterScenarioResearchAndTechLevelOptions`
- Target game version: RimWorld 1.7 only
- Main assembly: `ScenarioFactionTechLevel.dll`
- C# project: `Source/ScenarioFactionTechLevel/ScenarioFactionTechLevel.csproj`
- Build output: `1.7/Assemblies/ScenarioFactionTechLevel.dll`
- Root `LoadFolders.xml` explicitly loads `/` and `1.7` for v1.7 only.

## Behavior

- `ScenPart_SetTechLevel` applies the selected technology level to the player faction when a new game starts.
- The selected level is stored by `GameComponent_ScenarioFactionTechLevel` and restored when a save is loaded.
- Research projects below the selected technology tier are completed at game start. Archotech completes all eligible non-Anomaly research.
- Anomaly-tab research and Anomaly knowledge projects remain excluded, preserving the mod's existing behavior.
- Hidden starting research supplied by the selected scenario is not removed.

## Research completion safety

- Vanilla RimWorld 1.7 `ScenPart_StartingResearch.PostGameStart` calls `ResearchManager.FinishProject(project, false, null, false)`.
- Starting research in this mod must use the same arguments. In particular, completion letters must be disabled during `Scenario.PostGameStart`; the default `doCompletionLetter=true` is not appropriate for this initialization phase.
- Process research projects independently. An exception from one mod-added research project must be logged with its DefName and must not prevent the remaining starting projects from being processed.
- Skip projects that are already finished to avoid repeating completion side effects.

## Source map

- `ScenPart_SetTechLevel.cs`: scenario editor option and new-game behavior.
- `GameComponent_ScenarioFactionTechLevel.cs`: save/load persistence of the selected faction tech level.
- `Utility.cs`: original player-faction tech-level snapshots and tooltip research grouping.
- `1.7/Defs/Scenarios/ScenParts_Various.xml`: scenario-part Def registration.

## Build

- Run the repository-root `Build.bat` from a Windows installation under `RimWorld/Mods`.
- Set `RIMWORLD_GAME_DIR` when the game is not located at the default relative path.
- The project targets .NET 10 and references `Assembly-CSharp.dll` plus `UnityStubs.dll`.
- GitHub Actions checks out `RimWorldModBase/dll`, compiles the Release assembly, and commits only the generated mod DLL plus the required changelog update.
- Do not add UnityEngine.CoreModule.dll or Harmony unless the code begins using an API that requires them and the reference is verified.

## Compatibility and maintenance

- Preserve the original mod's license and attribution notices when changing inherited content.
- Do not remove hidden research assigned by scenarios.
- Keep Anomaly research excluded unless the user explicitly changes this behavior.
- For code changes, update `About/About.xml` version and the root `CHANGELOG.txt` according to RimWorldModBase release rules.
