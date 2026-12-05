using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.WorldMap.SubViews.Common.TipList;

public class WorldMapSecondaryTipListItem : UiPanelBase, IGridProxy<IWorldMapSecondaryTipItemParam>
{
	private static class EComponents
	{
		public const int TxtItemName = 0;

		public const int TxtItemDesc = 1;
	}

	public IScrollViewDelegate<IGridProxy<IWorldMapSecondaryTipItemParam>, IWorldMapSecondaryTipItemParam>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
	}

	public virtual void Refresh(IWorldMapSecondaryTipItemParam data, bool isSelected, int gridIndex)
	{
		UUIText? text = GetText(0);
		if (text != null)
		{
			text.SetText(data.Name, true);
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText(data.Desc, true);
		}
	}

	public void Clear()
	{
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public object GetKey(IWorldMapSecondaryTipItemParam data, int gridIndex)
	{
		return GridIndex;
	}

	protected UUIText? GetNameTxt()
	{
		return GetText(0);
	}

	protected UUIText? GetDescTxt()
	{
		return GetText(1);
	}
}
