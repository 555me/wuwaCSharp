using CSharpScript.Game.Common.Event;

public class RedDotActivityCorniceMeeting : RedDotBase
{
	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add<int>(EEventName.RefreshCorniceMeetingRedDot, EventCheckWithUid);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove<int>(EEventName.RefreshCorniceMeetingRedDot, EventCheckWithUid);
	}

	protected override bool OnCheck(int uid)
	{
		ActivityCorniceMeetingData currentActivityData = ActivityCorniceMeetingController.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			return false;
		}
		return currentActivityData.GetLevelEntryData(uid)?.GetRedDot() ?? false;
	}
}
