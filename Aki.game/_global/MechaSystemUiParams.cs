using System.Collections.Generic;
using CSharpScript.Game.Ui;

public record MechaSystemUiParams
{
	public bool DiyEntrance { get; init; }

	public bool SwitchVehicle { get; init; }

	public HashSet<EUiTabViewName>? Tabs { get; init; }

	public bool SwitchScene { get; init; }

	public bool PresetEntrance { get; init; }
}
