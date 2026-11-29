using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckSubLevelStateT
{
	public ECondition Type { get; set; }

	public EConditionCount ConditionCount { get; set; }

	public List<ICheckSubLevelStateConfigT> CheckList { get; set; }

	public ICheckSubLevelStateT()
	{
		Type = ECondition.CompareVar;
		ConditionCount = EConditionCount.All;
		CheckList = null;
	}
}
