using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITalkOptionConditionT
{
	public ETalkOptionPreConditionType Type { get; set; }

	public IConditionGroupT Conditions { get; set; }

	public ITalkOptionConditionT()
	{
		Type = ETalkOptionPreConditionType.PreOption;
		Conditions = null;
	}
}
