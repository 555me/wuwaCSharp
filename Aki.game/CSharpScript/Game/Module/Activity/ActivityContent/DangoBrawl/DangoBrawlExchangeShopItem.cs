using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlExchangeShopItem : UiPanelBase
{
	private enum EComponents
	{
		TexQuality,
		TexItemIcon,
		TxtLimitBuyNum,
		TxtItemName,
		TexPriceIcon,
		TxtPrice,
		TxtOriginPrice,
		TxtDiscount,
		DiscountItem,
		SellOutItem,
		LockItem,
		TxtLockItem,
		NewFlagItem,
		SelfItem
	}

	private DangoBrawlExchangeShopItemProxy? ItemProxy;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public void RefreshByData(DangoBrawlExchangeShopItemProxy data)
	{
		ItemProxy = data;
		RefreshQualityTexture();
		RefreshItemCost();
		RefreshItemIcon();
		RefreshItemName();
		RefreshLockState();
		RefreshSoldOutState();
		RefreshPurchaseLimit();
		RefreshDiscount();
		RefreshNewFlag();
		RefreshRaycastTarget();
	}

	private void RefreshQualityTexture()
	{
		if (ItemProxy != null)
		{
			UUITexture texture = GetTexture(0);
			string qualityTexturePath = ItemProxy.QualityTexturePath;
			if (string.IsNullOrEmpty(qualityTexturePath))
			{
				((UUIItem)texture).SetUIActive(false);
				return;
			}
			((UUIItem)texture).SetUIActive(true);
			SetTextureByPath(qualityTexturePath, texture);
		}
	}

	private void RefreshItemCost()
	{
		UUITexture texture = GetTexture(4);
		UUIText text = GetText(5);
		UUIText? text2 = GetText(6);
		((UUIItem)texture).SetUIActive(false);
		((UUIItem)text).SetUIActive(false);
		((UUIItem)text2).SetUIActive(false);
	}

	private void RefreshItemIcon()
	{
		if (ItemProxy == null)
		{
			return;
		}
		UUITexture texture = GetTexture(1);
		DangoBrawlExchangeShopItemProxy itemProxy = ItemProxy;
		((UUIItem)texture).SetUIActive(itemProxy.ItemTextureVisible);
		if (itemProxy.ItemTextureVisible)
		{
			if (itemProxy.ItemId > 0)
			{
				SetItemIcon(texture, itemProxy.ItemId);
			}
			else
			{
				SetTextureByPath(itemProxy.ItemTexturePath, texture);
			}
		}
	}

	private void RefreshItemName()
	{
		if (ItemProxy != null)
		{
			GameplayShopUtil.SetText(GetText(3), ItemProxy.ItemNameTextData);
		}
	}

	private void RefreshSoldOutState()
	{
		if (ItemProxy == null)
		{
			return;
		}
		UUIItem item = GetItem(9);
		DangoBrawlExchangeShopItemProxy itemProxy = ItemProxy;
		item.SetUIActive(itemProxy.SoldOutItemVisible);
		if (itemProxy.SoldOutItemVisible && itemProxy.SoldOutTextData != null)
		{
			UUIText soldOutLabelText = GetSoldOutLabelText(item);
			if (soldOutLabelText != null)
			{
				GameplayShopUtil.SetText(soldOutLabelText, itemProxy.SoldOutTextData);
			}
		}
	}

	private UUIText? GetSoldOutLabelText(UUIItem soldOutPanel)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		AActor owner = ((UActorComponent)soldOutPanel).GetOwner();
		if (owner != null)
		{
			UActorComponent componentByClass = owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()));
			UUIText val = (UUIText)(object)((componentByClass is UUIText) ? componentByClass : null);
			if (val != null)
			{
				return val;
			}
		}
		return FindTextInChildren(soldOutPanel);
	}

	private UUIText? FindTextInChildren(UUIItem ui)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int num = ui.GetAttachUIChildren().Num();
		for (int i = 0; i < num; i++)
		{
			UUIItem attachUIChild = ui.GetAttachUIChild(i);
			if (attachUIChild != null)
			{
				AActor owner = ((UActorComponent)attachUIChild).GetOwner();
				UActorComponent obj = ((owner != null) ? owner.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass())) : null);
				UUIText val = (UUIText)(object)((obj is UUIText) ? obj : null);
				if (val != null)
				{
					return val;
				}
				UUIText val2 = FindTextInChildren(attachUIChild);
				if (val2 != null)
				{
					return val2;
				}
			}
		}
		return null;
	}

	private void RefreshLockState()
	{
		GetItem(10).SetUIActive(false);
	}

	private void RefreshPurchaseLimit()
	{
		((UUIItem)GetText(2)).SetUIActive(false);
	}

	private void RefreshDiscount()
	{
		if (ItemProxy != null)
		{
			UUIItem item = GetItem(8);
			UUIText text = GetText(7);
			DangoBrawlExchangeShopItemProxy itemProxy = ItemProxy;
			item.SetUIActive(itemProxy.DiscountItemVisible);
			((UUIItem)text).SetUIActive(itemProxy.DiscountItemVisible);
			if (itemProxy.DiscountItemVisible && itemProxy.DiscountTextData != null)
			{
				GameplayShopUtil.SetText(text, itemProxy.DiscountTextData);
			}
		}
	}

	private void RefreshNewFlag()
	{
		UUIItem item = GetItem(12);
		if (ItemProxy == null || ItemProxy.LockItemVisible)
		{
			item.SetUIActive(false);
			return;
		}
		int num = ItemProxy.GoodsData?.GetGoodsId() ?? 0;
		if (num <= 0)
		{
			item.SetUIActive(false);
			return;
		}
		bool flag = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, num);
		item.SetUIActive(!flag);
	}

	private void RefreshRaycastTarget()
	{
		bool raycastTarget = ItemProxy?.RaycastTarget ?? false;
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetRaycastTarget(raycastTarget);
		}
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetRaycastTarget(raycastTarget);
		}
	}
}
