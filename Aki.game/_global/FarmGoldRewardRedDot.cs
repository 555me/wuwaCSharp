using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;

public class FarmGoldRewardRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.FarmGoldRefreshRewardRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.FarmGoldRefreshRewardRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(uId);
		if (activityById == null)
		{
			return false;
		}
		return (activityById as FarmGoldData).HaveRewardCanTake();
	}
}
