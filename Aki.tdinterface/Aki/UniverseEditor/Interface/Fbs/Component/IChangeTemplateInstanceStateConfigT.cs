using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IChangeTemplateInstanceStateConfigT
{
	public IConditionGroupT Condition { get; set; }

	public string State { get; set; }

	public IChangeTemplateInstanceStateConfigT()
	{
		Condition = null;
		State = null;
	}
}
