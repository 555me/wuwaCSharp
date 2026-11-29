using Aki.UniverseEditor.Interface.Fbs.Condition;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IReadPhoneMessageQuestConditionT
{
	public EChildQuest Type { get; set; }

	public IConditionGroupT PreConditions { get; set; }

	public int PhoneMessageId { get; set; }

	public ICompleteMessageQuestConditionT ProgressType { get; set; }

	public byte NullMask { get; set; }

	public IReadPhoneMessageQuestConditionT()
	{
		Type = EChildQuest.DoInteract;
		PreConditions = null;
		PhoneMessageId = 0;
		ProgressType = null;
		NullMask = 0;
	}
}
