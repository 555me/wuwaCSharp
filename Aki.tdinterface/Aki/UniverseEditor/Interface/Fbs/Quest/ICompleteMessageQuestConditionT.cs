namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICompleteMessageQuestConditionT
{
	public EPhoneMessageProgressType Type { get; set; }

	public ICompleteMessageQuestConditionT()
	{
		Type = EPhoneMessageProgressType.CompleteMessage;
	}
}
