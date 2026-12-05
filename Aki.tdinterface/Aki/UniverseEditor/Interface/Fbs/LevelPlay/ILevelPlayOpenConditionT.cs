using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class ILevelPlayOpenConditionT
{
	public EConditionCount Type { get; set; }

	public List<TAccessQuestConditionUnion> Conditions { get; set; }

	public bool DelayRefresh { get; set; }

	public byte NullMask { get; set; }

	public ILevelPlayOpenConditionT()
	{
		Type = EConditionCount.All;
		Conditions = null;
		DelayRefresh = false;
		NullMask = 0;
	}
}
