using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlShopItem : GridProxyAbstract<DangoBrawlShopItemProxy>
{
	private enum EShopItemComponent
	{
		TexItemQuality,
		TexItemIcon,
		TxtLimitBuyNum,
		TxtName,
		TexCostItemIcon,
		TxtCostPrice,
		TxtOriginalPrice,
		TxtDiscount,
		DiscountItem,
		SellOutItem,
		LockItem,
		TxtLockItem,
		NewFlagItem,
		BtnBuy
	}

	private DangoBrawlShopItemProxy? ItemProxy;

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
		span[num2] = (13, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (13, new Action(OnBtnBuyClick));
		BtnBindInfo = list2;
	}

	public override void Refresh(DangoBrawlShopItemProxy data, bool isSelected, int gridIndex)
	{
		ItemProxy = data;
		RefreshQualityTexture();
		RefreshItemCost();
		RefreshItemIcon();
		RefreshItemName();
		RefreshPriceInfo();
		RefreshLockState();
		RefreshSoldOutState();
		RefreshPurchaseLimit();
		RefreshDiscount();
		RefreshNewFlag();
	}

	public void RefreshQualityTexture()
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

	public void RefreshItemCost()
	{
		if (ItemProxy != null)
		{
			((UUIItem)GetTexture(4)).SetUIActive(ItemProxy.PriceItemVisible);
			((UUIItem)GetText(5)).SetUIActive(ItemProxy.PriceItemVisible);
		}
	}

	public void RefreshItemIcon()
	{
		if (ItemProxy == null)
		{
			return;
		}
		UUITexture texture = GetTexture(1);
		DangoBrawlShopItemProxy itemProxy = ItemProxy;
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

	public void RefreshItemName()
	{
		if (ItemProxy != null)
		{
			GameplayShopUtil.SetText(GetText(3), ItemProxy.ItemNameTextData);
		}
	}

	public void RefreshPriceInfo()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (ItemProxy != null)
		{
			DangoBrawlShopItemProxy itemProxy = ItemProxy;
			UUIText? text = GetText(5);
			GameplayShopUtil.SetText(text, itemProxy.NowPriceTextData);
			((UUIItem)text).SetColor(FColor.FromHex(itemProxy.NowPriceTextColor));
			UUITexture texture = GetTexture(4);
			((UUIItem)texture).SetUIActive(itemProxy.CurrencyIconVisible);
			if (itemProxy.CurrencyIconVisible && itemProxy.CurrencyId > 0)
			{
				SetItemIcon(texture, itemProxy.CurrencyId);
			}
			UUIText text2 = GetText(6);
			((UUIItem)text2).SetUIActive(itemProxy.OriginalPriceVisible);
			if (itemProxy.OriginalPriceVisible && itemProxy.OriginalPriceTextData != null)
			{
				GameplayShopUtil.SetText(text2, itemProxy.OriginalPriceTextData);
			}
		}
	}

	public void RefreshSoldOutState()
	{
		if (ItemProxy == null)
		{
			return;
		}
		UUIItem item = GetItem(9);
		DangoBrawlShopItemProxy itemProxy = ItemProxy;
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

	public void RefreshLockState()
	{
		if (ItemProxy != null)
		{
			UUIItem? item = GetItem(10);
			DangoBrawlShopItemProxy itemProxy = ItemProxy;
			item.SetUIActive(itemProxy.LockItemVisible);
			if (itemProxy.LockItemVisible && itemProxy.LockTextData != null)
			{
				GameplayShopUtil.SetText(GetText(11), itemProxy.LockTextData);
			}
		}
	}

	public void RefreshPurchaseLimit()
	{
		if (ItemProxy != null)
		{
			UUIText text = GetText(2);
			DangoBrawlShopItemProxy itemProxy = ItemProxy;
			((UUIItem)text).SetUIActive(itemProxy.BuyLimitCountTextVisible);
			if (itemProxy.BuyLimitCountTextVisible)
			{
				text.SetRichText(true);
				((UUIItem)text).SetAlpha(itemProxy.LimitCountAlpha);
				GameplayShopUtil.SetText(text, itemProxy.BuyLimitCountTextData);
			}
		}
	}

	public void RefreshDiscount()
	{
		if (ItemProxy != null)
		{
			UUIItem item = GetItem(8);
			UUIText text = GetText(7);
			DangoBrawlShopItemProxy itemProxy = ItemProxy;
			item.SetUIActive(itemProxy.DiscountItemVisible);
			((UUIItem)text).SetUIActive(itemProxy.DiscountItemVisible);
			if (itemProxy.DiscountItemVisible && itemProxy.DiscountTextData != null)
			{
				GameplayShopUtil.SetText(text, itemProxy.DiscountTextData);
			}
		}
	}

	public void RefreshNewFlag()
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

	private void OnBtnBuyClick()
	{
		DangoBrawlShopItemProxy? itemProxy = ItemProxy;
		if (itemProxy != null && itemProxy.RaycastTarget)
		{
			int num = ItemProxy.GoodsData?.GetGoodsId() ?? 0;
			bool flag = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, num);
			if (num > 0 && !flag)
			{
				NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, num);
				NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.PayShopTabItemChecked);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ItemProxy.ActivityId);
				RefreshNewFlag();
			}
			ItemProxy.OnBuyButtonClick();
		}
	}
}
