using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

public class FishingNormalTechCostItem : GridProxyAbstract<int>
{
	private class EComponentDefine
	{
		public const int Btn = 0;

		public const int TipsText = 1;

		public const int IconTexture = 2;

		public const int CostText = 3;
	}

	private int ItemId;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickBtn));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		AddEventListener();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add<IReadOnlyList<IProto_NormalItem>>(EEventName.OnAddCommonItemList, OnAddCommonItemList);
		EventSystem.Instance.Add<IReadOnlyList<int>>(EEventName.OnRemoveCommonItem, OnRemoveCommonItem);
		EventSystem.Instance.Add<IProto_NormalItem, int, int>(EEventName.OnCommonItemCountRefresh, OnCommonItemCountRefresh);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.OnAddCommonItemList, (Delegate)new Action<IReadOnlyList<IProto_NormalItem>>(OnAddCommonItemList));
		EventSystem.Instance.Remove(EEventName.OnRemoveCommonItem, (Delegate)new Action<IReadOnlyList<int>>(OnRemoveCommonItem));
		EventSystem.Instance.Remove(EEventName.OnCommonItemCountRefresh, (Delegate)new Action<IProto_NormalItem, int, int>(OnCommonItemCountRefresh));
	}

	private void OnAddCommonItemList(IReadOnlyList<IProto_NormalItem> normalItemList)
	{
		foreach (IProto_NormalItem normalItem in normalItemList)
		{
			if (ItemId == normalItem.Id)
			{
				RefreshCountText();
				break;
			}
		}
	}

	private void OnRemoveCommonItem(IReadOnlyList<int> configId)
	{
		bool flag = false;
		foreach (int item in configId)
		{
			if (item == ItemId)
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			RefreshCountText();
		}
	}

	private void OnCommonItemCountRefresh(IProto_NormalItem normalItem, int count, int lastCount)
	{
		if (ItemId == normalItem.Id)
		{
			RefreshCountText();
		}
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		ItemId = data;
		CSharpScript.Game.Module.Inventory.ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(data);
		if (itemConfigData != null)
		{
			SetTextureByPath(itemConfigData.IconSmall, GetTexture(2));
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ItemId);
			GetText(3).SetText($"{itemCountByConfigId}", true);
		}
	}

	private void RefreshCountText()
	{
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(ItemId);
		GetText(3).SetText($"{itemCountByConfigId}", true);
	}

	private void OnClickBtn()
	{
		if (ItemId != 0)
		{
			ItemController.Instance.OpenItemTipsByItemId(ItemId);
		}
	}
}
