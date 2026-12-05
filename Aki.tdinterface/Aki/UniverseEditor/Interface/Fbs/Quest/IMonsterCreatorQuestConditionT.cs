using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMonsterCreatorQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public string TidMonsterGroupName { get; set; }

	public List<int> MonsterCreatorEntityIds { get; set; }

	public TVarRefUnion PrefabVar { get; set; }

	public bool ShowMonsterMergedHpBar { get; set; }

	public IMonsterMergedHpBarSettingsT MonsterMergedHpBarSettings { get; set; }

	public List<ISpecificMonsterDeadPositionT> SpecificMonsterDeadPositions { get; set; }

	public byte NullMask { get; set; }

	public IMonsterCreatorQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		TidMonsterGroupName = null;
		MonsterCreatorEntityIds = null;
		PrefabVar = null;
		ShowMonsterMergedHpBar = false;
		MonsterMergedHpBarSettings = null;
		SpecificMonsterDeadPositions = null;
		NullMask = 0;
	}
}
