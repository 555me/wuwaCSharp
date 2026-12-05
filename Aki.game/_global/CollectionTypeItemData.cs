using Aki.Config;

public class CollectionTypeItemData : MultiTemplateGridDataBase<MotorFightItemType, CollectionTypeItem>
{
	public override int GetTemplateIndex()
	{
		return 0;
	}

	public override CollectionTypeItem CreateProxy()
	{
		return new CollectionTypeItem();
	}
}
