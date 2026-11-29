using CSharpScript.Game.Common.Event;

public class BossRushRewardRedDot : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.BossRefreshBossRushRewardRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.BossRefreshBossRushRewardRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int uId = 0)
	{
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(uId);
		if (activityById == null)
		{
			return false;
		}
		return (activityById as BossRushData).HaveRewardCanTake();
	}
}
