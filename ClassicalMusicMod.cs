using Terraria.ModLoader;

namespace ClassicalMusicMod
{
	// The Mod class itself has no logic. Everything lives in:
	//  - Common/Configs/MusicConfig.cs              -> the in-game settings menu (Mods -> Configs)
	//  - Common/Data/*                              -> the list of songs and vanilla music slots
	//  - Common/Systems/MusicReplacementSystem.cs   -> the code that swaps vanilla music for ours
	//  - Common/Systems/LegacyConfigImporter.cs     -> one-time import of the old JSON config (v1.0.x)
	//
	// Every .ogg/.mp3/.wav in Assets/Music is registered automatically by tModLoader as a music track,
	// because its path contains a folder named "Music".
	public class ClassicalMusicMod : Mod
	{
	}
}
