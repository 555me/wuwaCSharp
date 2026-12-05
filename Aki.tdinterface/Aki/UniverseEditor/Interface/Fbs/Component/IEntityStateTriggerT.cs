using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEntityStateTriggerT
{
	public IEntityGroupConditionT GroupCondition { get; set; }

	public List<IActionInfoT> SuccessActions { get; set; }

	public List<IActionInfoT> FailActions { get; set; }

	public IConditionGroupT Condition { get; set; }

	public byte NullMask { get; set; }

	public IEntityStateTriggerT()
	{
		GroupCondition = null;
		SuccessActions = null;
		FailActions = null;
		Condition = null;
		NullMask = 0;
	}
}
