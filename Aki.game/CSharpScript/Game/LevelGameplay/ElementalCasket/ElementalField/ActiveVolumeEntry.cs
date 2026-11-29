using System;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public class ActiveVolumeEntry : IActiveVolumeEntry
{
	public Nullable ElementalType { get; set; }

	public required IElementalFieldVolume Volume { get; set; }
}
