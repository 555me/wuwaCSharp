using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

internal class ConvertShowItem : UiPanelBase
{
	private LoopScrollView<CommonItemSmallItemGrid, TItem>? ItemScrollView;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUILoopScrollViewComponent? loopScrollViewComponent = GetLoopScrollViewComponent(1);
		AActor owner = ((UActorComponent)GetItem(2)).GetOwner();
		ItemScrollView = new LoopScrollView<CommonItemSmallItemGrid, TItem>(loopScrollViewComponent, (AUIBaseActor?)(object)((owner is AUIBaseActor) ? owner : null), OnGridProxyCreate);
	}

	private CommonItemSmallItemGrid OnGridProxyCreate()
	{
		CommonItemSmallItemGrid commonItemSmallItemGrid = new CommonItemSmallItemGrid();
		commonItemSmallItemGrid.SetAllowClickBack(isAllow: false);
		commonItemSmallItemGrid.BindOnExtendToggleClicked((MediumItemGridExtendCallback callback) =>
		{
			TItem tItem = (TItem)callback.Data;
			ItemController.Instance.OpenItemTipsByItemId(tItem.ItemData.ItemId, canSkip: false);
		});
		return commonItemSmallItemGrid;
	}

	public void Refresh(string title, IReadOnlyList<TItem> itemList)
	{
		ItemScrollView?.RefreshByData(itemList);
		GetText(0).ShowTextNew(title);
	}
}
