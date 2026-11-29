using System;

public class CollectionGridItemData : MultiTemplateGridDataBase<MotorcycleArrowCollectionItemData, CollectionGridItem>
{
	public Action<MotorcycleArrowCollectionItemData, CollectionGridItem> OnClickCb;

	public override int GetTemplateIndex()
	{
		return 1;
	}

	public override CollectionGridItem CreateProxy()
	{
		CollectionGridItem proxy = new CollectionGridItem();
		proxy.OnClickCb = (MotorcycleArrowCollectionItemData data) =>
		{
			OnClickCb(data, proxy);
		};
		return proxy;
	}
}
