using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonEntranceTowerDefenceItem : UiPanelBase
{
	private enum EComponent
	{
		PhantomScroll,
		HelpButton,
		TitleText,
		SubTitleItem,
		SubTitleNumText,
		UpItem
	}

	private InstanceDungeonEntranceTowerDefenceItemData? ItemDataHandle;

	private GenericScrollViewNew<CommonItemSmallItemGrid, TItem>? PhantomScroll;

	protected override void OnRegisterComponent()
	{
		int num = 6;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (1, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		PhantomScroll = new GenericScrollViewNew<CommonItemSmallItemGrid, TItem>(GetScrollViewWithScrollbar(0), CreatePropItem);
		GetItem(3).SetUIActive(false);
		GetItem(5).SetUIActive(false);
		SetButtonUiActive(1, value: false);
		if (ItemDataHandle != null)
		{
			RefreshItem(ItemDataHandle.Data);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "TowerDefence_Vison");
	}

	private CommonItemSmallItemGrid CreatePropItem()
	{
		return new CommonItemSmallItemGrid();
	}

	public void RefreshItem(List<TItem> data)
	{
		if (InAsyncLoading())
		{
			ItemDataHandle = new InstanceDungeonEntranceTowerDefenceItemData
			{
				Data = data
			};
			return;
		}
		PhantomScroll.RefreshByData(data, () =>
		{
			foreach (CommonItemSmallItemGrid scrollItem in PhantomScroll.GetScrollItemList())
			{
				scrollItem.SetQuality();
				scrollItem.SetAllowClickBack(isAllow: false);
			}
		});
	}
}
