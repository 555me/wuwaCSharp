using System;

namespace CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;

public class ElementalFieldVolumeProvider : IElementalFieldVolumeProvider
{
	public required Func<Nullable> GetElementalType { get; init; }

	public required Func<bool> IsEnabled { get; init; }

	public required Func<IElementalFieldVolume?> GetVolume { get; init; }
}
