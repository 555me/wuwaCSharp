using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHookLockPointConditionT
{
	public ECondition Type { get; set; }

	public List<int> EntityIds { get; set; }

	public byte NullMask { get; set; }

	public ICheckHookLockPointConditionT()
	{
		Type = ECondition.CompareVar;
		EntityIds = null;
		NullMask = 0;
	}
}
