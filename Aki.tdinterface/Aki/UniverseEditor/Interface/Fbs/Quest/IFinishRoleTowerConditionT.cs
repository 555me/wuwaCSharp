using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishRoleTowerConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TRoleTowerConditionStepUnion Step { get; set; }

	public TVarRefUnion Batch { get; set; }

	public IFinishRoleTowerConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Step = null;
		Batch = null;
	}
}
