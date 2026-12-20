namespace Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;

public class AreaTitleGridData : MultiTemplateGridDataBase<ArchipelagoAreaData, AreaTitleItem>
{
	private readonly ActivityArchipelagoData Activity;

	public AreaTitleGridData(ArchipelagoAreaData data, ActivityArchipelagoData activity)
	{
		Data = data;
		Activity = activity;
	}

	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override AreaTitleItem CreateProxy()
	{
		return new AreaTitleItem(Activity);
	}
}
