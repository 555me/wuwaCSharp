using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICompareVarConditionInQuestFailedT
{
	public EConditionCount Count { get; set; }

	public List<ICompareVarInChildQuestT> Conditions { get; set; }

	public ICompareVarConditionInQuestFailedT()
	{
		Count = EConditionCount.All;
		Conditions = null;
	}
}
