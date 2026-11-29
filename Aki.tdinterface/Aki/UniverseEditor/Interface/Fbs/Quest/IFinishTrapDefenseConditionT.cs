using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishTrapDefenseConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public TTrapDefenseConditionStepUnion Step { get; set; }

	public TVarRefUnion Batch { get; set; }

	public bool NeedArchive { get; set; }

	public byte NullMask { get; set; }

	public IFinishTrapDefenseConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		Step = null;
		Batch = null;
		NeedArchive = false;
		NullMask = 0;
	}
}
