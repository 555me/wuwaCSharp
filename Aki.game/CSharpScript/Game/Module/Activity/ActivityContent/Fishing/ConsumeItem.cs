using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

internal class ConsumeItem : UiPanelBase
{
	private class EConsumeItem
	{
		public const int Icon = 0;

		public const int Text = 1;

		public const int Btn = 2;
	}

	private int ItemId;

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
		span[num2] = (2, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action(OnClick));
		BtnBindInfo = list2;
	}

	private void OnClick()
	{
		ItemController.Instance.OpenItemTipsByItemId(ItemId);
	}

	protected override void OnStart()
	{
		EventSystem.Instance.Add<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, RefreshCount);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountRefresh, (Delegate)new Action<IProto_NormalItem, int, int>(RefreshCount));
	}

	private void RefreshCount(IProto_NormalItem normalItem, int i, int arg3)
	{
		Refresh(ItemId);
	}

	public void Refresh(int itemId)
	{
		ItemId = itemId;
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemId);
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText(itemCountByConfigId.ToString(), true);
		}
		SetItemIcon(GetTexture(0), itemId);
	}
}
