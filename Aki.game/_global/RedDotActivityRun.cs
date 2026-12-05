using CSharpScript.Game.Common.Event;

public class RedDotActivityRun : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshRunActivityRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshRunActivityRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int uid = 0)
	{
		return ActivityRunModel.Instance.GetActivityRunData(uid)?.GetRedPoint() ?? false;
	}
}
