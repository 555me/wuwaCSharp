using CSharpScript.Game.Common.Event;

public class FragmentMemoryCollectRewardRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.FragmentRewardRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.FragmentRewardRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return FragmentMemoryModel.Instance.GetCollectDataById(uId)?.GetIfCanGetReward() ?? false;
	}
}
