using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishBvbChallengeT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int BvbChallengeId { get; set; }

	public IFinishBvbChallengeT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		BvbChallengeId = 0;
	}
}
