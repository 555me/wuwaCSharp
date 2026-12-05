using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Module.Util.Layout;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews;

public class MapSubViewRewardPanel : UiPanelBase
{
	public static class ERewardItemBarChildCom
	{
		public const int UiTextInstanceTitle = 0;

		public const int UiItemContainer = 1;

		public const int UiItemItem = 2;
	}

	private GenericLayoutNew<MapSubViewRewardItem>? ConsumeList;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIGridLayout));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		ConsumeList = new GenericLayoutNew<MapSubViewRewardItem>((UUILayoutBase)(object)GetGridLayout(1), CreatePropItem);
	}

	private ILayoutItem<MapSubViewRewardItem>? CreatePropItem(object data, UUIItem uiitem, int index)
	{
		MapSubViewRewardItem mapSubViewRewardItem = new MapSubViewRewardItem();
		mapSubViewRewardItem.Initialize(((UActorComponent)uiitem).GetOwner());
		mapSubViewRewardItem.Refresh((TItem)data, isSelected: false, index);
		return new LayoutItem<MapSubViewRewardItem>
		{
			Key = index,
			Value = mapSubViewRewardItem
		};
	}

	public void RebuildRewardsByData(TItem[] data)
	{
		ConsumeList.RebuildLayoutByDataNew(data);
	}

	public void SetTitleNewTxt(string newTxtId)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(0), newTxtId);
	}
}
