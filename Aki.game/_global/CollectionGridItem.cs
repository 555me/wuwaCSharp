using System;
using System.Collections.Generic;
using UnrealEngine;

public class CollectionGridItem : SyncGridProxyAbstract<MotorcycleArrowCollectionItemData>
{
	private static class ECollectionGridItemComponents
	{
		public const int ItemBaseGrid = 0;
	}

	private CollectionGridItemPanel? GridItem;

	public Action<MotorcycleArrowCollectionItemData> OnClickCb;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUIItem)) };
	}

	protected override void OnStart()
	{
		base.OnStart();
		GridItem = new CollectionGridItemPanel();
		GridItem.CreateThenShowByActor(((UActorComponent)GetItem(0)).GetOwner());
		GridItem.OnClickCallBack = OnClickCb;
	}

	public override void Refresh(MotorcycleArrowCollectionItemData data)
	{
		GridItem?.Refresh(data);
	}

	public void SetToggleState(bool state)
	{
		GridItem?.SetToggleState(state);
	}
}
