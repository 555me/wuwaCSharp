using System;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public interface IElementalFieldVolumeProvider
{
	Func<Nullable> GetElementalType { get; }

	Func<bool> IsEnabled { get; }

	Func<IElementalFieldVolume?> GetVolume { get; }
}
