using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public interface ITowerDefensePhantomSkillItemInBattleData
{
	string Skill { get; set; }

	string Description { get; set; }

	List<string>? DescriptionArgs { get; set; }

	bool IsUnlock { get; set; }

	bool IsCurrent { get; set; }
}
