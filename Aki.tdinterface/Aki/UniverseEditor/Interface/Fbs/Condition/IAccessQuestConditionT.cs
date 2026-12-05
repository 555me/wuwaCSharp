using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IAccessQuestConditionT
{
	public EConditionCount Type { get; set; }

	public List<TAccessQuestConditionUnion> Conditions { get; set; }

	public byte NullMask { get; set; }

	public IAccessQuestConditionT()
	{
		Type = EConditionCount.All;
		Conditions = null;
		NullMask = 0;
	}
}
