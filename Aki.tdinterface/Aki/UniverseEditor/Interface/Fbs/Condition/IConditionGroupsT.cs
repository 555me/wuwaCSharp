using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IConditionGroupsT
{
	public EConditionCount Type { get; set; }

	public List<IConditionGroupT> Conditions { get; set; }

	public IConditionGroupsT()
	{
		Type = EConditionCount.All;
		Conditions = null;
	}
}
