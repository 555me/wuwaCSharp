using System;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public interface IActiveVolumeEntry
{
	Nullable ElementalType { get; set; }

	IElementalFieldVolume Volume { get; set; }
}
