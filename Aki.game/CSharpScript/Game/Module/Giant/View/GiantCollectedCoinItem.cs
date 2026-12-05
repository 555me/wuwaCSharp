using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Giant.View;

public class GiantCollectedCoinItem : UiPanelBase, IGridProxy<IGiantCollectedCoinData>
{
	private int ItemId;

	public IScrollViewDelegate<IGridProxy<IGiantCollectedCoinData>, IGiantCollectedCoinData>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	public void Refresh(IGiantCollectedCoinData data, bool isSelected, int gridIndex)
	{
		ItemId = data.ItemId;
		string text = InventoryConfig.Instance.GetItemConfigData(ItemId)?.Icon;
		if (text != null)
		{
			SetTextureShowUntilLoaded(text, GetTexture(0));
		}
		UUIText? text2 = GetText(1);
		if (text2 != null)
		{
			text2.SetText($"{data.Count}", true);
		}
		RefreshQualityColor();
	}

	private void RefreshQualityColor()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		string[] collectedCoinQualityColorHex = GiantDefine.CollectedCoinQualityColorHex;
		int itemQuality = GiantConfig.GetItemQuality(ItemId);
		string text = ((itemQuality >= 0 && itemQuality < collectedCoinQualityColorHex.Length) ? collectedCoinQualityColorHex[itemQuality] : collectedCoinQualityColorHex[^1]);
		UUISprite? sprite = GetSprite(2);
		if (sprite != null)
		{
			((UUIItem)sprite).SetColor(FColor.FromHex(text));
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

	public object GetKey(IGiantCollectedCoinData data, int gridIndex)
	{
		return data.ItemId;
	}
}
