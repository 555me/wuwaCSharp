namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class AreaTaskGridData : MultiTemplateGridDataBase<IAreaTaskItemData, AreaTaskItem>
{
	private readonly ActivityRealmBetweenData Activity;

	public AreaTaskGridData(ActivityTaskData taskData, RealmBetweenAreaData areaData, ActivityRealmBetweenData activity)
	{
		Data = new IAreaTaskItemData
		{
			TaskData = taskData,
			AreaData = areaData
		};
		Activity = activity;
	}

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override AreaTaskItem CreateProxy()
	{
		return new AreaTaskItem(Activity);
	}
}
