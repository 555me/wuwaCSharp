using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ILevelAIStateT
{
	public int StateId { get; set; }

	public string StateName { get; set; }

	public IConditionGroupT Condition { get; set; }

	public TLevelAIBehaviourUnion Behaviour { get; set; }

	public ILevelAIStateT()
	{
		StateId = 0;
		StateName = null;
		Condition = null;
		Behaviour = null;
	}
}
