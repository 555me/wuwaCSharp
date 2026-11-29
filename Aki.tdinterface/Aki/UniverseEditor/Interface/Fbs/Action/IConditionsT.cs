using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IConditionsT
{
	public string LogicOpType { get; set; }

	public List<IConditionT> Conditions { get; set; }

	public IConditionsT()
	{
		LogicOpType = null;
		Conditions = null;
	}
}
