# Ancano’s Mantle

**Keep Ancano’s College routines and his cloak.**

AI-generated source and documentation for Skyrim Special Edition.

Ancano’s NPC record controls his inventory and also his perks, spells, class and routines. If Cloaks and Capes loads after Immersive College of Winterhold, its outfit edit can reintroduce an older version of those gameplay fields. This patcher compares the enabled records for Ancano (`01E7D7:Skyrim.esm`). For each of configuration, actor effects, perks, AI data, packages, class and player skills it restores the College value only when the field still matches the pre-College record. It keeps the winner’s equipment, face, scripts, factions and other fields.

The College plugin must precede Cloaks and Capes. If a third NPC editor has its own Ancano override, the patcher skips him. It also skips a deleted or templated actor, a changed identity, a field with competing values or a field already forwarded by a compatibility patch.

## Supported mods

| Mod and author file | Reference version | Role | Plugin or assets |
|---|---|---|---|
| [Immersive College of Winterhold SE](https://www.nexusmods.com/skyrimspecialedition/mods/17004?tab=files&file_id=173454) | 6.2 | Gameplay source | `CollegeOfWinterholdImmersive.esp` |
| [Cloaks and Capes](https://www.nexusmods.com/skyrimspecialedition/mods/2019?tab=files&file_id=35552) | 1.4 | Winning outfit mod | `Cloaks&Capes.esp` |

Reference versions identify the linked author files. Other versions with the same plugin names still undergo the same record checks.

## Install and check

1. Install the source mods with their author-listed dependencies and follow their asset and plugin ordering instructions. Install the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) and [Synthesis](https://github.com/Mutagen-Modding/Synthesis/releases).
2. In Synthesis select Skyrim Special Edition and add this repository as a Git patcher, or open its local solution. Select `AncanosMantle/AncanosMantle.csproj`. Use the pinned project dependencies (Mutagen Skyrim 0.53.1 and Synthesis 0.35.5). Run once after your source plugins so their overrides are visible. Keep any existing author compatibility patches in place.
3. Generate into a separate output. The standalone plugin is ESL-flagged and adds no new FormIDs. Shared output groups retain their own format. Check the patch log and inspect Ancano’s spells, perks, class, AI and inventory in xEdit. Visit the College, observe his normal routine and check his outfit. A zero-change run is a valid result.

To build the source separately run `dotnet build AncanosMantle.sln -c Release`. The code targets the Skyrim Special Edition record format. Compilation and record comparisons cannot establish appearance, quest or AI behavior in game. Keep a backup of your last generated output before replacing it.

## Verification

Offline Release compilation and a read-only check using Ancano from the College and Cloaks and Capes produced one in-memory override in the selected source pair. Empty inputs, a changed winner and an unknown intervening NPC editor were also checked. The comparison used a reduced plugin order and wrote no game files. Behavior in a full load order and in-game appearance remain to be tested.

## Contributors

- [ShadowPandah](https://github.com/ShadowPandah) chose the compatibility goals and maintains this project.
- [OpenAI Codex](https://github.com/codex) contributed the AI-generated implementation, documentation and checks.

The linked mods and upstream tools belong to their respective authors.
