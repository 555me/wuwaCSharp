using CSharpScript.Game.Common.Event;

public class ActivityExData
{
	protected int ActivityId;

	public ActivityExData(int id)
	{
		ActivityId = id;
	}

	public int GetActivityId()
	{
		return ActivityId;
	}

	protected void RefreshActivityRedPoint()
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
	}
}
