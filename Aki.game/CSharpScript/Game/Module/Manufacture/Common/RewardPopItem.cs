using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class RewardPopItem : UiPanelBase
{
	private class ECommonPopItemDefine
	{
		public const int IconTexture = 4;

		public const int QualitySprite = 5;

		public const int NumText = 8;

		public const int ItemButton = 9;
	}

	private ICommonPopItemData? ItemData;

	public RewardPopItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUISprite));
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
		span2[num] = (9, new Action(OnClick));
		BtnBindInfo = list2;
	}

	public void Update(ICommonPopItemData data)
	{
		ItemData = data;
		SetIcon();
		SetQuality();
		SetCount();
	}

	private void SetIcon()
	{
		SetItemIcon(GetTexture(4), ItemData.ItemId);
	}

	private void SetQuality()
	{
		SetItemQualityIcon(GetSprite(5), ItemData.ItemId, null, (EQualityIconType)0);
	}

	private void SetCount()
	{
		GetText(8).SetText(ItemData.ItemNum.ToString(), true);
	}

	private void OnClick()
	{
		ItemController.Instance.OpenItemTipsByItemId(ItemData.ItemId);
	}
}
