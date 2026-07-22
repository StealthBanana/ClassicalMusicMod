# Classical Music Overhaul

Replaces Terraria's soundtrack with banger classical music (at least mostly classical). Works by replacing the vanilla music with the music uploaded into a music file,

---

## 1. Setup

Copy this folder into:
`Documents\My Games\Terraria\tModLoader\ModSources\ClassicalMusicMod`

## 2. Adding music

Drop `.ogg` (preferred), `.mp3`, or `.wav` files into `Assets/Music/`.

The first time the mod runs, it creates a config file at:
`Documents\My Games\Terraria\tModLoader\ModConfigs\ClassicalMusicMod_TrackMapping.json`

Edit it - fill in a `File` (the filename in `Assets/Music/`, with **no extension**)
and set `Enabled: true` for each track you want to replace:

```json
{ "Key": "OverworldDay", "File": "Beethoven_Symphony5", "Enabled": true },
{ "Key": "Boss1", "File": "Wagner_RideOfTheValkyries", "Enabled": true }
```


## 3. Full list of `Key` values

**Day/night & biomes:** `OverworldDay`, `Night`, `Eerie`, `AltOverworldDay`,
`DayRemix`, `TheHallow`, `Ocean`, `OceanNight`, `Desert`, `Jungle`,
`JungleNight`, `JungleUnderground`, `Graveyard`, `Snow`, `Ice`, `WindyDay`

**Underground & caves:** `Temple`, `Dungeon`, `Mushrooms`, `Corruption`,
`Crimson`, `UndergroundCorruption`, `UndergroundCrimson`,
`UndergroundHallow`, `UndergroundDesert`, `Underground`, `AltUnderground`

**Environment:** `Sandstorm`, `Hell`, `Eclipse`, `Space`, `SpaceDay`,
`Shimmer`, `Rain`, `MorningRain`, `Monsoon`

**Events:** `PumpkinMoon`, `FrostMoon`, `SlimeRain`, `GoblinInvasion`,
`PirateInvasion`, `OldOnesArmy`

**Bosses:** `Boss1` through `Boss5`, `DukeFishron`, `QueenSlime`,
`Deerclops`, `Plantera`, `MartianMadness`, `TheTowers`, `EmpressOfLight`,
`LunarBoss`

**Town & menus:** `TownDay`, `TownNight`, `Title`, `MenuMusic`, `Credits`

Not included: The 19 "Otherworldly" tracks.