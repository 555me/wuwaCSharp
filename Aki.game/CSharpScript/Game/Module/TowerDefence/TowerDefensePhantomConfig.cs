using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefensePhantomConfig : ITowerDefensePhantomConfig
{
	public int Id { get; set; }

	public int PhantomItemId { get; set; }

	public int ActivityId { get; set; }

	public string PhantomNameTextId { get; set; }

	public string PhantomTypeTextId { get; set; }

	public string TypeIconPath { get; set; }

	public string MarkResourceId { get; set; }

	public int MaxLevel { get; set; }

	public List<ITowerDefensePhantomConfigSkillData> SkillDataList { get; set; }
}
