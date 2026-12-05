namespace CSharpScript.Game.Module.SkipInterface.SkipTask;

public class SkipTaskActivity : global::SkipTask
{
	protected override void OnRun(params object?[] data)
	{
		int num = ((data[0] is string s) ? int.Parse(s) : ((int)data[0]));
		if (num > 0)
		{
			ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(num);
			if (activityById == null || !activityById.CheckIfInShowTime())
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("ActivityAdvice");
			}
		}
		ActivityController.Instance.OpenActivityById(num);
		Finish();
	}
}
