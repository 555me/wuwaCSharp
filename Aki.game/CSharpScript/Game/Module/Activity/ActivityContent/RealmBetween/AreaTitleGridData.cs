namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class AreaTitleGridData : MultiTemplateGridDataBase<RealmBetweenAreaData, AreaTitleItem>
{
	private readonly ActivityRealmBetweenData Activity;

	public AreaTitleGridData(RealmBetweenAreaData data, ActivityRealmBetweenData activity)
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
