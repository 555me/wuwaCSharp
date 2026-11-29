using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IBuffAreaStateConfigT
{
	public string State { get; set; }

	public List<long> BuffIds { get; set; }

	public IConditionGroupT Condition { get; set; }

	public IBuffAreaStateConfigT()
	{
		State = null;
		BuffIds = null;
		Condition = null;
	}
}
