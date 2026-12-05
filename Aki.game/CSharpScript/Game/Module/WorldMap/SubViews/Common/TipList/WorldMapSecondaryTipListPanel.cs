using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Common.TipList;

public class WorldMapSecondaryTipListPanel : UiPanelBase
{
	public static class EComponents
	{
		public const int PnlMapTipsListItemA = 0;

		public const int PnlList = 1;
	}

	private GenericLayout<WorldMapSecondaryTipListItem, IWorldMapSecondaryTipItemParam>? TipsLayout;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIVerticalLayout verticalLayout = GetVerticalLayout(0);
		TipsLayout = new GenericLayout<WorldMapSecondaryTipListItem, IWorldMapSecondaryTipItemParam>((UUILayoutBase)(object)verticalLayout, CreateListItem);
	}

	protected virtual WorldMapSecondaryTipListItem CreateListItem()
	{
		return new WorldMapSecondaryTipListItem();
	}

	protected override void OnBeforeDestroy()
	{
		TipsLayout?.ClearChildren();
	}

	public void RefreshByData(List<IWorldMapSecondaryTipItemParam> data)
	{
		TipsLayout?.RefreshByData(data);
	}
}
