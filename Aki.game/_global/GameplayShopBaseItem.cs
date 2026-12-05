using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class GameplayShopBaseItem : UiPanelBase
{
	private enum EComponent
	{
		QualitySprite,
		BottomBgSprite,
		ItemTexture,
		TipsButton,
		BuyLimitCountText,
		NameText,
		PriceItem,
		CurrencyIcon,
		NowPriceText,
		OriginalPriceText,
		PriceTipsText,
		RedDot,
		BigItemIconTexture,
		NormalItemBg
	}

	protected IGameplayShopItemBaseProxy? BaseItemProxy;

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUISprite));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIText));
		num2++;
		span[num2] = (6, typeof(UUIItem));
		num2++;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUITexture));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(OnTipsButtonClick));
		BtnBindInfo = list2;
	}

	public void RefreshByData(IGameplayShopItemBaseProxy data)
	{
		BaseItemProxy = data;
		RefreshQualitySprite();
		RefreshBottomBgSprite();
		RefreshItemTexture();
		RefreshTipsButton();
		RefreshBuyLimitCountTextText();
		RefreshNameText();
		RefreshPriceItem();
		RefreshPriceTipsText();
		RefreshRedDot();
		RefreshBigItemIconTexture();
		RefreshNormalItemBg();
		RefreshRaycastTarget();
	}

	public void RefreshQualitySprite()
	{
		if (BaseItemProxy != null)
		{
			SetSpriteByPath(BaseItemProxy.QualitySpritePath, GetSprite(0), setSize: false);
		}
	}

	public void RefreshBottomBgSprite()
	{
		if (BaseItemProxy != null)
		{
			((UUIItem)GetSprite(1)).SetUIActive(BaseItemProxy.BottomBgVisible);
		}
	}

	public void RefreshItemTexture()
	{
		if (BaseItemProxy == null)
		{
			return;
		}
		UUITexture texture = GetTexture(2);
		((UUIItem)texture).SetUIActive(BaseItemProxy.ItemTextureVisible);
		if (BaseItemProxy.ItemTextureVisible)
		{
			if (BaseItemProxy.ItemId > 0)
			{
				SetItemIcon(texture, BaseItemProxy.ItemId);
			}
			else
			{
				SetTextureByPath(BaseItemProxy.ItemTexturePath, texture);
			}
		}
	}

	public void RefreshTipsButton()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		if (BaseItemProxy != null)
		{
			((ULGUIBehaviour)GetButton(3)).RootUIComp.Get().SetUIActive(BaseItemProxy.TipsButtonVisible);
		}
	}

	public void RefreshBuyLimitCountTextText()
	{
		if (BaseItemProxy != null)
		{
			UUIText text = GetText(4);
			((UUIItem)text).SetUIActive(BaseItemProxy.BuyLimitCountTextVisible);
			if (BaseItemProxy.BuyLimitCountTextVisible)
			{
				GameplayShopUtil.SetText(text, BaseItemProxy.BuyLimitCountTextData);
			}
		}
	}

	public void RefreshNameText()
	{
		if (BaseItemProxy != null)
		{
			GameplayShopUtil.SetText(GetText(5), BaseItemProxy.ItemNameTextData);
		}
	}

	public void RefreshPriceItem()
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (BaseItemProxy == null)
		{
			return;
		}
		GetItem(6).SetUIActive(BaseItemProxy.PriceItemVisible);
		if (BaseItemProxy.PriceItemVisible)
		{
			UUITexture texture = GetTexture(7);
			((UUIItem)texture).SetUIActive(BaseItemProxy.CurrencyIconVisible);
			if (BaseItemProxy.CurrencyIconVisible)
			{
				SetItemIcon(texture, BaseItemProxy.CurrencyId);
			}
			UUIText? text = GetText(8);
			GameplayShopUtil.SetText(text, BaseItemProxy.NowPriceTextData);
			((UUIItem)text).SetColor(FColor.FromHex(BaseItemProxy.NowPriceTextColor));
			UUIText text2 = GetText(9);
			((UUIItem)text2).SetUIActive(BaseItemProxy.OriginalPriceVisible);
			if (BaseItemProxy.OriginalPriceVisible)
			{
				GameplayShopUtil.SetText(text2, BaseItemProxy.OriginalPriceTextData);
			}
		}
	}

	public void RefreshPriceTipsText()
	{
		if (BaseItemProxy != null)
		{
			UUIText text = GetText(10);
			((UUIItem)text).SetUIActive(BaseItemProxy.PriceTipsTextVisible);
			if (BaseItemProxy.PriceTipsTextVisible)
			{
				GameplayShopUtil.SetText(text, BaseItemProxy.PriceTipsTextData);
			}
		}
	}

	public void RefreshRedDot()
	{
		if (BaseItemProxy != null)
		{
			GetItem(11).SetUIActive(BaseItemProxy.RedDotVisible);
		}
	}

	public void RefreshBigItemIconTexture()
	{
		if (BaseItemProxy != null)
		{
			UUITexture texture = GetTexture(12);
			((UUIItem)texture).SetUIActive(BaseItemProxy.BigItemIconVisible);
			if (BaseItemProxy.BigItemIconVisible)
			{
				SetTextureByPath(BaseItemProxy.BigItemIconTexturePath, texture);
			}
		}
	}

	public void RefreshNormalItemBg()
	{
		if (BaseItemProxy != null)
		{
			GetItem(13).SetUIActive(BaseItemProxy.ItemBgItemVisible);
		}
	}

	public void RefreshRaycastTarget()
	{
		if (BaseItemProxy != null)
		{
			RootItem.SetRaycastTarget(BaseItemProxy.RaycastTarget);
		}
	}

	private void OnTipsButtonClick()
	{
		if (BaseItemProxy != null)
		{
			BaseItemProxy.OnTipsButtonClick();
		}
	}
}
