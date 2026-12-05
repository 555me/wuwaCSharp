using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConditionalNpcPerformOnInteractT
{
	public IConditionGroupT Condition { get; set; }

	public INpcPerformOnInteractT Perform { get; set; }

	public IConditionalNpcPerformOnInteractT()
	{
		Condition = null;
		Perform = null;
	}
}
