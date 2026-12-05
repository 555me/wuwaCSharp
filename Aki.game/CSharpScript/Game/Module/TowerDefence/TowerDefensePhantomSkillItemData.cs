using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefensePhantomSkillItemData : ITowerDefensePhantomSkillItemData
{
	public string SkillTextId { get; set; }

	public string Level { get; set; }

	public string DescriptionTextId { get; set; }

	public List<string>? DescriptionArgs { get; set; }
}
