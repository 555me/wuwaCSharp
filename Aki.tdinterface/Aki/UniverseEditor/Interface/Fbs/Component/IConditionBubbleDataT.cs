using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConditionBubbleDataT
{
	public IConditionGroupT Condition { get; set; }

	public IBubbleDataT Flow { get; set; }

	public IConditionBubbleDataT()
	{
		Condition = null;
		Flow = null;
	}
}
