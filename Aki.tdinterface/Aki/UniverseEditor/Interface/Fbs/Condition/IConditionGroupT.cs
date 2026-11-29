using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IConditionGroupT
{
	public EConditionCount Type { get; set; }

	public List<ICondition2_UnionUnion> Conditions { get; set; }

	public IConditionGroupT()
	{
		Type = EConditionCount.All;
		Conditions = null;
	}
}
