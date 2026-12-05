using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IGiantTriggerConditionGroupT
{
	public EGiantConditionCount Type { get; set; }

	public List<TGiantTriggerConditionUnion> Conditions { get; set; }

	public IGiantTriggerConditionGroupT()
	{
		Type = EGiantConditionCount.All;
		Conditions = null;
	}
}
