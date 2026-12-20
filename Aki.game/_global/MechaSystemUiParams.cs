using System.Collections.Generic;
using CSharpScript.Game.Ui;

public record MechaSystemUiParams
{
	public bool DiyEntrance { get; init; }

	public bool SwitchVehicle { get; init; }

	public HashSet<EUiTabViewName>? Tabs { get; init; }

	public bool SwitchScene { get; init; }

	public bool PresetEntrance { get; init; }

	public bool EquipEntrance { get; init; }

	public bool LevelUpEntrance { get; init; }

	public bool SkillUpgradeEntrance { get; init; }

	public bool SkillRecommend { get; init; }

	public bool SkillInputTeachJump { get; init; }
}
