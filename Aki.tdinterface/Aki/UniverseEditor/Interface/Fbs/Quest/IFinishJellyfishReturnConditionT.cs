using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFinishJellyfishReturnConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int StartPosEntityId { get; set; }

	public float StartRadius { get; set; }

	public int EndPosEntityId { get; set; }

	public float EndRadius { get; set; }

	public string LevelConfigDa { get; set; }

	public IFinishJellyfishReturnConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		StartPosEntityId = 0;
		StartRadius = 0f;
		EndPosEntityId = 0;
		EndRadius = 0f;
		LevelConfigDa = null;
	}
}
