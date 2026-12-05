using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefensePhantomSkillItemInBattleData : ITowerDefensePhantomSkillItemInBattleData
{
	public string Skill { get; set; }

	public string Description { get; set; }

	public List<string>? DescriptionArgs { get; set; }

	public bool IsUnlock { get; set; }

	public bool IsCurrent { get; set; }
}
