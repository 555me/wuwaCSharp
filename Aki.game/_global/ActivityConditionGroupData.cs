using CSharpScript.Game.Ui;

public class ActivityConditionGroupData : UiPopViewData
{
	public int ActivityId { get; }

	public ActivityConditionGroupData(int activityId)
	{
		ActivityId = activityId;
	}
}
