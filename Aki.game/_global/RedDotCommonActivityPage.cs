using CSharpScript.Game.Common.Event;

public class RedDotCommonActivityPage : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.ActivityEntrance;
	}

	protected override bool IsMultiple()
	{
		return true;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCommonActivityRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCommonActivityRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int uid)
	{
		return ActivityModel.Instance.GetActivityRedDotState(uid);
	}
}
