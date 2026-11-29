using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IWalkingPatternConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int SplineEntityId { get; set; }

	public int EndEntityId { get; set; }

	public TVarRefUnion ScoreVar { get; set; }

	public IWalkingPatternConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		SplineEntityId = 0;
		EndEntityId = 0;
		ScoreVar = null;
	}
}
