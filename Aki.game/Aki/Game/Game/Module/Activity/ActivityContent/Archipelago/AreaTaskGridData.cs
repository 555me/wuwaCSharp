namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class AreaTaskGridData : MultiTemplateGridDataBase<ArchipelagoAreaTaskItemData, AreaTaskItem>
{
	private readonly ActivityArchipelagoData Activity;

	public AreaTaskGridData(ActivityTaskData taskData, ArchipelagoAreaData areaData, ActivityArchipelagoData activity)
	{
		Data = new ArchipelagoAreaTaskItemData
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
