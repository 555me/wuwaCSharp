using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Shop;

public class PinballShopRowItem : GridProxyAbstract<List<PinballShopItemProxy>>
{
	private enum ERowComponent
	{
		ItemPanel,
		ShopItem
	}

	private const int MAX_ITEMS_PER_ROW = 5;

	private UUIItem? PanelItem;

	private UUIItem? TemplateItem;

	private readonly List<UUIItem> ItemSlots = new List<UUIItem>();

	private readonly List<PinballShopGridItem?> SlotProxies = new List<PinballShopGridItem>();

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
		BtnBindInfo = new List<(int, Delegate)>();
	}

	protected override void OnStart()
	{
		PanelItem = GetItem(0);
		TemplateItem = GetItem(1);
		UUIItem? panelItem = PanelItem;
		if (panelItem != null && ((UnrealObject)panelItem).IsValid())
		{
			UUIItem? templateItem = TemplateItem;
			if (templateItem != null && ((UnrealObject)templateItem).IsValid())
			{
				TemplateItem.SetUIParent(PanelItem, false);
				TemplateItem.SetUIActive(false);
			}
		}
	}

	public override void Refresh(List<PinballShopItemProxy> data, bool isSelected, int gridIndex)
	{
		GridIndex = gridIndex;
		int num = Math.Min(data.Count, 5);
		EnsureSlots(num);
		EnsureSlotProxiesCreated(num);
		for (int i = 0; i < num; i++)
		{
			UUIItem val = ItemSlots[i];
			PinballShopGridItem pinballShopGridItem = SlotProxies[i];
			PinballShopItemProxy data2 = data[i];
			if (val != null && pinballShopGridItem != null)
			{
				val.SetUIActive(true);
				pinballShopGridItem.Refresh(data2, isSelected: false, gridIndex * 5 + i);
			}
		}
		for (int j = num; j < ItemSlots.Count; j++)
		{
			UUIItem val2 = ItemSlots[j];
			if (val2 != null)
			{
				val2.SetUIActive(false);
			}
		}
	}

	public override void Clear()
	{
	}

	public override void OnSelected(bool fireEvent)
	{
	}

	public override void OnDeselected(bool fireEvent)
	{
	}

	public override object GetKey(List<PinballShopItemProxy> data, int gridIndex)
	{
		return gridIndex;
	}

	private void EnsureSlots(int needCount)
	{
		int num = Math.Min(needCount, 5);
		UUIItem? panelItem = PanelItem;
		if (panelItem == null || !((UnrealObject)panelItem).IsValid())
		{
			return;
		}
		UUIItem? templateItem = TemplateItem;
		if (templateItem == null || !((UnrealObject)templateItem).IsValid())
		{
			return;
		}
		if (num <= 0)
		{
			TemplateItem.SetUIActive(false);
			return;
		}
		if (ItemSlots.Count == 0)
		{
			ItemSlots.Add(TemplateItem);
		}
		int num2 = num - ItemSlots.Count;
		for (int i = 0; i < num2; i++)
		{
			UUIItem val = LguiUtil.Instance.CopyItem(TemplateItem, (USceneComponent?)(object)PanelItem);
			val.SetUIActive(false);
			ItemSlots.Add(val);
		}
		int num3 = 5 - SlotProxies.Count;
		for (int j = 0; j < num3; j++)
		{
			SlotProxies.Add(null);
		}
	}

	private void EnsureSlotProxiesCreated(int needCount)
	{
		for (int i = 0; i < needCount; i++)
		{
			if (SlotProxies[i] == null)
			{
				UUIItem val = ItemSlots[i];
				AActor val2 = ((val != null) ? ((UActorComponent)val).GetOwner() : null);
				if (val2 != null)
				{
					PinballShopGridItem pinballShopGridItem = new PinballShopGridItem();
					pinballShopGridItem.CreateThenShowByActor(val2);
					SlotProxies[i] = pinballShopGridItem;
				}
			}
		}
	}
}
