using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckEntityLockedConditionT
{
	public ECondition Type { get; set; }

	public List<int> Entities { get; set; }

	public bool IsLocked { get; set; }

	public ICheckEntityLockedConditionT()
	{
		Type = ECondition.CompareVar;
		Entities = null;
		IsLocked = false;
	}
}
