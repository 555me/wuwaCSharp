using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishSurvivorsRougeConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TSurvivorsRougeConditionStepUnion Step { get; set; }

	public TVarRefUnion Batch { get; set; }

	public IFinishSurvivorsRougeConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Step = null;
		Batch = null;
	}
}
