using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public interface ITowerDefensePhantomSkillItemData
{
	string SkillTextId { get; set; }

	string Level { get; set; }

	string DescriptionTextId { get; set; }

	List<string>? DescriptionArgs { get; set; }
}
