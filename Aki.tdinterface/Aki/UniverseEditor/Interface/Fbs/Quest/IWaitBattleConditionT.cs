using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWaitBattleConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public EConditionCount Count { get; set; }

	public List<TBattleConditionUnion> Option { get; set; }

	public IWaitBattleConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Count = EConditionCount.All;
		Option = null;
	}
}
