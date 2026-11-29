using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IGramophoneCheckConditionT
{
	public ECommonMatchType CheckType { get; set; }

	public List<int> PlayList { get; set; }

	public IGramophoneCheckConditionT()
	{
		CheckType = ECommonMatchType.MatchAll;
		PlayList = null;
	}
}
