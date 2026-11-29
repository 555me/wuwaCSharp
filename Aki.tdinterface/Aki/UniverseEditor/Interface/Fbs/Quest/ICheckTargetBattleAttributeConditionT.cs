using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckTargetBattleAttributeConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public EConditionCount Count { get; set; }

	public List<TTargetBattleAttributeUnion> Option { get; set; }

	public ICheckTargetBattleAttributeConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Count = EConditionCount.All;
		Option = null;
	}
}
