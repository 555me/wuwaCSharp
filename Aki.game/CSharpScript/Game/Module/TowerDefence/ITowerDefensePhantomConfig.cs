using System.Collections.Generic;

namespace CSharpScript.Game.Module.TowerDefence;

public interface ITowerDefensePhantomConfig
{
	int Id { get; set; }

	int PhantomItemId { get; set; }

	int ActivityId { get; set; }

	string PhantomNameTextId { get; set; }

	string PhantomTypeTextId { get; set; }

	string TypeIconPath { get; set; }

	string MarkResourceId { get; set; }

	int MaxLevel { get; set; }

	List<ITowerDefensePhantomConfigSkillData> SkillDataList { get; set; }
}
