using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ConsumeItem : GridProxyAbstract<TCommonMultipleConsumeData>
{
	private class EConsumeItem
	{
		public const int SelectedSprite = 0;

		public const int EmptyItem = 1;

		public const int MaterialItem = 2;

		public const int ChipSprite = 3;

		public const int IconTexture = 4;

		public const int QualitySprite = 5;

		public const int ResonanceText = 6;

		public const int ResonanceItem = 7;

		public const int BottomText = 8;

		public const int Button = 9;
	}

	protected ConsumeItemData? Data;

	protected TConsumeItemFunction? ButtonFunction;

	public EUiViewName? BelongView;

	public ConsumeItem(UUIItem? uiItem = null, EUiViewName? belongView = null)
	{
		BelongView = belongView;
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 10;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUISprite));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (9, new Action(ButtonClick));
		BtnBindInfo = list2;
	}

	private void ButtonClick()
	{
		if (ButtonFunction != null)
		{
			ButtonFunction(Data?.IncId, Data?.ItemId);
		}
	}

	protected void SetIconState()
	{
		InventoryDefine.GetItemData getItemData = new InventoryDefine.GetItemData(Data.ItemId, Data.IncId);
		ItemDataBase itemDataBase = InventoryModel.Instance.GetItemDataBase(getItemData)[0];
		UUITexture texture = GetTexture(4);
		SetItemIcon(texture, itemDataBase.GetConfigId(), BelongView);
		UUISprite sprite = GetSprite(5);
		SetItemQualityIcon(sprite, itemDataBase.GetConfigId(), BelongView, (EQualityIconType)0);
		UUIText text = GetText(6);
		UUIItem item = GetItem(7);
		if (Data.ResonanceLevel != 0)
		{
			item.SetUIActive(true);
			text.SetText(Data.ResonanceLevel.ToString(), true);
		}
		else
		{
			item.SetUIActive(false);
		}
		UUISprite sprite2 = GetSprite(3);
		if (!string.IsNullOrEmpty(Data.ChipPath))
		{
			((UUIItem)sprite2).SetUIActive(true);
			SetSpriteByPath(Data.ChipPath, sprite2, setSize: false);
		}
		else
		{
			((UUIItem)sprite2).SetUIActive(false);
		}
	}

	public override void Refresh(TCommonMultipleConsumeData data, bool isSelected, int gridIndex)
	{
		ConsumeItemData data2 = null;
		if (data.ItemData != null)
		{
			data2 = ConsumeItemUtil.GetConsumeItemData(data.ItemData, data.Count);
		}
		UpdateItem(data2);
	}

	public void UpdateItem(ConsumeItemData? data)
	{
		UUIItem item = GetItem(1);
		UUIItem item2 = GetItem(2);
		if (data == null)
		{
			Data = data;
			item.SetUIActive(true);
			item2.SetUIActive(false);
		}
		else
		{
			Data = data;
			SetIconState();
			item.SetUIActive(false);
			item2.SetUIActive(true);
			GetText(8).SetText(Data.BottomText, true);
		}
	}

	public void SetButtonFunction(TConsumeItemFunction buttonFunction)
	{
		ButtonFunction = buttonFunction;
	}
}
