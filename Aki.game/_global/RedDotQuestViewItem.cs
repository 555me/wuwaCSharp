using CSharpScript.Game.Common.Event;

public class RedDotQuestViewItem : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.OnQuestRedDotStateChange, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.OnQuestRedDotStateChange, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return QuestNewModel.Instance.CheckQuestRedDotDataState(uId) == true;
	}
}
