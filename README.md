# Classical Music Overhaul

Replaces Terraria's soundtrack with banger classical music (at least mostly classical). Every biome, boss, event, the town, the main menu and the credits get a hand-picked piece, and players can change any of them in-game.

- **Built for:** tModLoader **1.4.4 stable** (the version Calamity, Thorium and the other big mods run on, December 2026). The 1.4.5 port of tModLoader is still in development, see [Porting to 1.4.5](#porting-to-145-later).
- **Side:** client only. Each player picks their own music, and it works in multiplayer without the server needing the mod.

---

## 1. For players: changing the music

- **In a world:** press Esc → **Settings** → **Mod Configuration** → **Classical Music**.
- **From the main menu:** **Workshop** → **Manage Mods** → **Mod Configuration** (or the small gear icon next to the mod).

Changes apply as soon as you press **Save**, with no reload needed.

| Setting | What it does |
|---|---|
| **Enable classical music** | Master switch. Off = the normal vanilla soundtrack, without disabling the mod. |
| **Replace alternate & Otherworldly tracks** | Alternate versions of a track (alternate day/underground themes, the Don't Dig Up remix, and the whole Otherworldly soundtrack) play the same song as their main track. Turn off to hear vanilla music for those. |
| **One setting per track** | Pick any bundled song, or **Vanilla (don't replace)** to keep the original for that track. |

Settings are saved to `Documents\My Games\Terraria\tModLoader\ModConfigs\ClassicalMusicMod_MusicConfig.json`.

**Updating from 1.0.x:** the old `ClassicalMusicMod_TrackMapping.json` is imported automatically on first launch and then renamed to `ClassicalMusicMod_TrackMapping.json.old`. Editing JSON by hand is no longer needed.

---

## 2. For the developer: project setup

The source lives in:
`Documents\My Games\Terraria\tModLoader\ModSources\ClassicalMusicMod`
(on this PC that's under OneDrive: `C:\Users\steal\OneDrive\Documents\My Games\Terraria\tModLoader\ModSources\ClassicalMusicMod`)

```
ClassicalMusicMod/
├─ build.txt                       version, author, side = Client, build ignore list
├─ description.txt                 in-game mod description
├─ description_workshop.txt        Steam Workshop page text (Steam BBCode)
├─ changelog.txt                   Steam "change notes" for the next upload
├─ icon.png                        80×80 icon in the in-game Mods list
├─ icon_workshop.png               Steam Workshop thumbnail
├─ ClassicalMusicMod.cs            the Mod class (empty on purpose)
├─ Assets/Music/*.ogg              the songs (auto-registered by tModLoader)
├─ Common/
│  ├─ Configs/MusicConfig.cs       the in-game settings page + default song for each track
│  ├─ Data/SongLibrary.cs          the Song list and Song → file name table
│  ├─ Data/SongJsonConverter.cs    saves songs by name; tolerates unknown names
│  ├─ Data/TrackDefinition.cs      small data types used by the catalog
│  ├─ Data/TrackCatalog.cs         which vanilla tracks exist + which ones follow which
│  └─ Systems/
│     ├─ MusicReplacementSystem.cs the music-swapping logic
│     └─ LegacyConfigImporter.cs   one-time import of the old v1.0.x JSON
└─ Localization/en-US_Mods.ClassicalMusicMod.hjson   all text shown in the config menu
```

---

## 3. Adding or swapping a song

1. Drop the file into `Assets/Music/`. `.ogg` is preferred; `.mp3` and `.wav` also work. Keep the file name simple (letters, numbers, spaces).
2. In `Common/Data/SongLibrary.cs`:
   - add a value to the `Song` enum, e.g. `BoleroRavel,`
   - add a line to `FileNames`, e.g. `[Song.BoleroRavel] = "Bolero Ravel",` (the exact file name, **no extension**, case-sensitive)
3. In `Localization/en-US_Mods.ClassicalMusicMod.hjson`, under `Song`, add how it should appear in the menu:
   ```hjson
   BoleroRavel: {
       Label: Bolero (Ravel)
       Tooltip: ""
   }
   ```
   (If you forget, tModLoader adds a placeholder entry for you when the mod loads.)
4. Optional: make it the default for a track by changing that field in `Common/Configs/MusicConfig.cs`. **Change both the `[DefaultValue(...)]` and the `= Song...` value** so they match.
5. Rebuild (section 5).

If a file is in `Assets/Music` but not listed, or listed but missing, the mod writes a line about it to the log (see Troubleshooting) instead of crashing.

---

## 4. Track list

These are the setting names in `MusicConfig.cs` (they also match the old 1.0.x JSON keys).

**Surface:** `OverworldDay`, `Night`, `WindyDay`, `TheHallow`, `Corruption`, `Crimson`, `Desert`, `Ocean`, `OceanNight`, `Jungle`, `JungleNight`, `Snow`, `Mushrooms`, `Graveyard`, `Space` (night), `SpaceDay`

**Underground:** `Underground`, `UndergroundCorruption`, `UndergroundCrimson`, `UndergroundHallow`, `UndergroundDesert`, `JungleUnderground`, `Ice`, `Shimmer`, `Dungeon`, `Temple`, `Hell`

**Weather & sky:** `Rain`, `MorningRain`, `Monsoon`, `Sandstorm`, `Eerie` (Blood Moon), `Eclipse`

**Events:** `SlimeRain`, `GoblinInvasion`, `PirateInvasion`, `OldOnesArmy`, `PumpkinMoon`, `FrostMoon`, `MartianMadness`, `TheTowers` (Celestial Pillars)

**Bosses:** `Boss1` (Eye of Cthulhu, King Slime, Eater of Worlds, Skeletron, Skeletron Prime, any boss without its own theme), `Boss2` (Wall of Flesh, The Twins), `Boss3` (Brain of Cthulhu, The Destroyer, Frost Legion), `Boss4` (Golem, Lunatic Cultist), `Boss5` (Queen Bee), `QueenSlime`, `Deerclops`, `Plantera`, `EmpressOfLight`, `DukeFishron`, `LunarBoss` (Moon Lord)

**Town & menus:** `TownDay`, `TownNight`, `MenuMusic`, `Title` (classic 1.3.5.3 menu style; vanilla by default), `Credits`

**Follow automatically** (no setting of their own; controlled by *Replace alternate & Otherworldly tracks*): alternate Overworld Day, alternate Underground, Don't Dig Up day remix, console menu theme, and all 27 Otherworldly tracks. Each one plays its matching main track's song. The looping half of the menu theme always follows `MenuMusic`.

**Never replaced:** the ambient rain and wind sound loops (music IDs 28 and 45). They play on top of the music.

---

## 5. Building, testing and publishing

1. Close any open world, then in tModLoader go to **Workshop → Develop Mods**.
2. Click **Build** next to Classical Music. Fix anything red in the build log (there shouldn't be anything). Yellow `CS1701` warnings about `System.Runtime` are normal for every mod and can be ignored.
3. Go back to the main menu. The music should fade over to Gnossienne No. 1 within a few seconds and stay on it.
4. Test in a world, then publish with **Publish** on the same Develop Mods screen. Raise `version` in `build.txt` before each upload. tModLoader won't publish a version that isn't higher than the one already on the Workshop. Also update `changelog.txt`, which becomes the Steam change notes.

---

## 6. How it works

Every file in `Assets/Music` is registered by tModLoader as an ordinary modded music track (because it sits in a folder named `Music`).
Each update, vanilla Terraria decides which track it wants (`Main.newMusic`). `MusicReplacementSystem` hooks the call that happens right before that choice takes effect (`LegacyAudioSystem.UpdateMisc`). If the chosen track is one we replace, it points the game at our song instead. From there, the game's normal code plays, fades and loops it.

Compared to v1.0 (which overwrote the game's internal audio array with reflection), this:
- can't leave destroyed tracks behind when the mod is reloaded or disabled (the cause of the silence/crash bug);
- survives resource-pack reloads;
- streams each song once instead of loading full copies into RAM per track;
- lets tracks that share a song (e.g. Rain and Monsoon) continue smoothly instead of restarting;
- fixes the main menu, which switches from track 50 to a second "loop" track 51 that v1.0 didn't replace.

A second small hook keeps **Music Box** recording working: while the recording code runs, it sees the original vanilla track number, so you still get e.g. *Music Box (Overworld Day)*, which then plays the classical song.

---

## 7. Troubleshooting

- **Logs:** `Documents\My Games\Terraria\tModLoader\Logs\client.log`. Search for `[ClassicalMusicMod]`. On load you should see a line like *"Music settings applied: 88 vanilla tracks will play classical music."*
- **A track plays vanilla music:** check it isn't set to *Vanilla* in the config, that *Enable classical music* is on, and look in the log for a missing-file warning.
- **Another mod's boss/biome music plays instead:** that's expected. Modded content with its own music is left alone on purpose.
- **Settings got weird:** in the config menu, use **Restore Defaults**, or delete `ModConfigs\ClassicalMusicMod_MusicConfig.json`.

---

## Porting to 1.4.5 (later)

When tModLoader 1.4.5 becomes stable, run **tModPorter** on the mod (the *Run tModPorter* button next to the mod in Develop Mods), then update `Common/Data/TrackCatalog.cs`. 1.4.5 renames many `MusicID` names (e.g. `Night` → `OverworldNight`, `Boss4` → `Golem`, `Credits` → `JourneysEnd`) and adds new tracks. The rest of the mod uses only stable tModLoader APIs. 1.4.4 and 1.4.5 versions of a mod can both live on the Workshop at the same time.
