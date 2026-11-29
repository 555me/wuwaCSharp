using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKillChildQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public List<int> ExistTargets { get; set; }

	public List<int> TargetsToAwake { get; set; }

	public TVarRefUnion PrefabVar { get; set; }

	public List<IEntityDeadPositionT> EntityDeadPositions { get; set; }

	public List<ISpecificMonsterDeadPositionT> SpecificMonsterDeadPositions { get; set; }

	public byte NullMask { get; set; }

	public IKillChildQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		ExistTargets = null;
		TargetsToAwake = null;
		PrefabVar = null;
		EntityDeadPositions = null;
		SpecificMonsterDeadPositions = null;
		NullMask = 0;
	}
}
