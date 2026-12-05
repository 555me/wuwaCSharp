using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConditionHitConfigT
{
	public IConditionGroupT Conditions { get; set; }

	public string State { get; set; }

	public IConditionHitConfigT()
	{
		Conditions = null;
		State = null;
	}
}
