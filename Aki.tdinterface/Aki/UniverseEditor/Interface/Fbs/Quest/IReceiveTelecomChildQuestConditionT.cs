using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IReceiveTelecomChildQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int TelecomId { get; set; }

	public bool IsAutoAnswer { get; set; }

	public byte NullMask { get; set; }

	public IReceiveTelecomChildQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		TelecomId = 0;
		IsAutoAnswer = false;
		NullMask = 0;
	}
}
