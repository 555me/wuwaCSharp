using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishKurotatoConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TKurotatoConditionStepUnion Step { get; set; }

	public TVarRefUnion Batch { get; set; }

	public IFinishKurotatoConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Step = null;
		Batch = null;
	}
}
