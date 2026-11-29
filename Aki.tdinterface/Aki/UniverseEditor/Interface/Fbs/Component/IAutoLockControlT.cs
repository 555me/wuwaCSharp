using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IAutoLockControlT
{
	public IConditionGroupT EnableCondition { get; set; }

	public IConditionGroupT DisableCondition { get; set; }

	public IAutoLockControlT()
	{
		EnableCondition = null;
		DisableCondition = null;
	}
}
