using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GameplayShopItem : UiPanelBase
{
	private enum EComponent
	{
		BaseItem,
		DiscountItem,
		DiscountText,
		LabelSprite,
		LabelItem,
		LeftTimeItem,
		LeftTimeText,
		ReSellText,
		BuyButton,
		ReUpTimeItem,
		ReUpTimeText,
		LabelText,
		LeftTopItem,
		SoldOutItem,
		SoldOutText,
		LockItem,
		LockText,
		NewFlagItem
	}

	protected IGameplayShopItemProxy? ItemProxy;

	protected GameplayShopBaseItem? BaseItem;

	protected override void OnRegisterComponent()
	{
		int num = 18;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUISprite));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIItem));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIText));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnBuyButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		BaseItem = new GameplayShopBaseItem();
		BaseItem.CreateThenShowByActor(((UActorComponent)GetItem(0)).GetOwner());
	}

	public void RefreshByData(IGameplayShopItemProxy data)
	{
		ItemProxy = data;
		RefreshBaseItem();
		RefreshDiscountItem();
		RefreshLabelItem();
		RefreshLeftTimeItem();
		RefreshReSellText();
		RefreshSoldOutItem();
		RefreshLockItem();
		RefreshNewFlagItem();
		RefreshRaycastTarget();
	}

	public void RefreshBaseItem()
	{
		if (ItemProxy != null && BaseItem != null)
		{
			BaseItem.RefreshByData(ItemProxy);
		}
	}

	public void RefreshDiscountItem()
	{
		if (ItemProxy != null)
		{
			GetItem(1).SetUIActive(ItemProxy.DiscountItemVisible);
			if (ItemProxy.DiscountItemVisible)
			{
				GameplayShopUtil.SetText(GetText(2), ItemProxy.DiscountTextData);
			}
		}
	}

	public void RefreshLabelItem()
	{
		if (ItemProxy != null)
		{
			GetItem(4).SetUIActive(ItemProxy.LabelVisible);
			if (ItemProxy.LabelVisible)
			{
				GameplayShopUtil.SetText(GetText(11), ItemProxy.LabelTextData);
			}
		}
	}

	public void RefreshLeftTimeItem()
	{
		if (ItemProxy != null)
		{
			GetItem(5).SetUIActive(ItemProxy.LeftTimeItemVisible);
			if (ItemProxy.LeftTimeItemVisible)
			{
				GameplayShopUtil.SetText(GetText(6), ItemProxy.LeftTimeTextData);
			}
		}
	}

	public void RefreshReSellText()
	{
		if (ItemProxy != null)
		{
			UUIText text = GetText(7);
			((UUIItem)text).SetUIActive(ItemProxy.ReSellItemVisible);
			if (ItemProxy.ReSellItemVisible)
			{
				GameplayShopUtil.SetText(text, ItemProxy.ReSellTextData);
			}
		}
	}

	public void RefreshSoldOutItem()
	{
		if (ItemProxy != null)
		{
			GetItem(13).SetUIActive(ItemProxy.SoldOutItemVisible);
			if (ItemProxy.SoldOutItemVisible)
			{
				GameplayShopUtil.SetText(GetText(14), ItemProxy.SoldOutTextData);
			}
		}
	}

	public void RefreshLockItem()
	{
		if (ItemProxy != null)
		{
			GetItem(15).SetUIActive(ItemProxy.LockItemVisible);
			if (ItemProxy.LockItemVisible)
			{
				GameplayShopUtil.SetText(GetText(16), ItemProxy.LockTextData);
			}
		}
	}

	public void RefreshNewFlagItem()
	{
		if (ItemProxy != null)
		{
			GetItem(17).SetUIActive(ItemProxy.TagNewItemVisible);
		}
	}

	public void RefreshRaycastTarget()
	{
		if (ItemProxy != null)
		{
			RootItem.SetRaycastTarget(ItemProxy.RaycastTarget);
		}
	}

	private void OnBuyButtonClick()
	{
		if (ItemProxy != null)
		{
			ItemProxy.OnBuyButtonClick();
		}
	}
}
