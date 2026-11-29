using CSharpScript.Game.Common.Event;

public class FragmentMemoryTopicCollectRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.FragmentRewardTopicRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.FragmentRewardTopicRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FragmentMemoryModel.Instance.GetTopicDataById(uId)?.GetCollectRedDotState() ?? false;
	}
}
