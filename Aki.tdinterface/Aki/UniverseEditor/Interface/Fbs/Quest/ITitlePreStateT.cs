using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITitlePreStateT
{
	public string TidPreStateTitle { get; set; }

	public IConditionGroupT SwitchConditions { get; set; }

	public ITitlePreStateT()
	{
		TidPreStateTitle = null;
		SwitchConditions = null;
	}
}
