using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVisibleConditionGroupT
{
	public List<TVisibleConditionUnion> Conditions { get; set; }

	public IVisibleConditionGroupT()
	{
		Conditions = null;
	}
}
