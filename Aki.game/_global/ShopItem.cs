using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class ShopItem : UiPanelBase
{
	private enum EShopItemDefine
	{
		Button,
		Name,
		Icon,
		Quality,
		Quality2,
		Count,
		CurrencyIcon,
		PriceText,
		OriginalPriceText,
		PurchaseLimitText,
		LimitTimeText,
		UnLockItem,
		LockItem,
		LockConditionItem,
		LockConditionText,
		LockLimitText
	}

	private const int SECONDS_PER_DAY = 86400;

	private readonly FColor red = new FColor(byte.MaxValue, (byte)0, (byte)0, byte.MaxValue);

	private readonly FColor soldOutColor = FColor.FromHex("FFFFFFFF");

	private readonly FColor coinNotEnoughColor = FColor.FromHex("9D2437FF");

	public ShopItemFullInfo? ItemInfo;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUIText)),
			(2, typeof(UUITexture)),
			(3, typeof(UUISprite)),
			(4, typeof(UUISprite)),
			(5, typeof(UUIText)),
			(6, typeof(UUITexture)),
			(7, typeof(UUIText)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUIText)),
			(15, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(ButtonClick)) };
	}

	public void UpdateItem(ShopItemFullInfo data)
	{
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		if (data != null)
		{
			RootItem.SetAsLastHierarchy();
			ItemInfo = data;
			SetItemIcon(GetTexture(2), ItemInfo.ItemId);
			SetItemQualityIcon(GetSprite(3), ItemInfo.ItemId, null, (EQualityIconType)0);
			SetItemQualityIcon(GetSprite(4), ItemInfo.ItemId, null, (EQualityIconType)0);
			LguiUtil.Instance.SetLocalText(GetText(5), "ShowCount", new _003C_003Ez__ReadOnlySingleElementList<object>(data.StackSize));
			ItemConfig itemInfo = ItemInfo.ItemInfo;
			LguiUtil.Instance.SetLocalTextNew(GetText(1), itemInfo.Name);
			SetItemIcon(GetTexture(6), data.GetMoneyId());
			if (!data.IsAffordable())
			{
				((UUIItem)GetText(7)).SetColor(coinNotEnoughColor);
			}
			GetText(7).SetText(data.GetDefaultPrice().ToString(), true);
			GetText(8).SetText($"<s>{ItemInfo.GetOriginalPrice()}</s>", true);
			((UUIItem)GetText(8)).SetUIActive(ItemInfo.GetOriginalPrice() != -1);
			UpdateLockState();
			UpdateLimitTime();
		}
	}

	protected void UpdateLockState()
	{
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		bool flag = ItemInfo.IsInteractive();
		GetItem(12).SetUIActive(!flag);
		GetItem(11).SetAlpha((!flag) ? 0.5f : 1f);
		GetItem(13).SetUIActive(!ItemInfo.IsUnlocked());
		((UUIItem)GetText(9)).SetUIActive(ItemInfo.BuyLimit != -1);
		if (ItemInfo.BuyLimit != -1)
		{
			((UUIItem)GetText(9)).SetUIActive(true);
			LguiUtil.Instance.SetLocalText(GetText(9), "ShopItemLimitCount", new _003C_003Ez__ReadOnlyArray<object>(new object[2]
			{
				ItemInfo.BuyLimit - ItemInfo.BoughtCount,
				ItemInfo.BuyLimit
			}));
		}
		if (!ItemInfo.IsUnlocked())
		{
			((UUIItem)GetText(15)).SetUIActive(false);
			LguiUtil.Instance.SetLocalTextNew(GetText(14), ItemInfo.LockInfo);
		}
		else if (ItemInfo.IsSoldOut())
		{
			((UUIItem)GetText(15)).SetColor(soldOutColor);
			((UUIItem)GetText(15)).SetUIActive(true);
			LguiUtil.Instance.SetLocalText(GetText(15), "ShopItemSoldOut");
		}
		else if (ItemInfo.IsOutOfDate())
		{
			LguiUtil.Instance.SetLocalText(GetText(15), "ShopItemTimeout");
			((UUIItem)GetText(15)).SetColor(red);
			((UUIItem)GetText(15)).SetUIActive(true);
		}
	}

	protected void UpdateLimitTime()
	{
		if (ItemInfo.EndTime != 0)
		{
			double num = (double)ItemInfo.EndTime - TimeUtil.Instance.GetServerTimeStamp();
			int num2 = (int)(num / 86400.0);
			if (num2 > 0)
			{
				LguiUtil.Instance.SetLocalText(GetText(10), "ShopItemLimitTime1", new _003C_003Ez__ReadOnlySingleElementList<object>(num2));
			}
			else if (num2 == 0)
			{
				int num3 = (int)(num / 3600.0);
				int num4 = (int)(num / 60.0) % 60;
				LguiUtil.Instance.SetLocalText(GetText(10), "ShopItemLimitTime2", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num3, num4 }));
			}
		}
		((UUIItem)GetText(10)).SetUIActive(ItemInfo.InSaleTime());
	}

	public void Tick()
	{
		UpdateLockState();
		UpdateLimitTime();
	}

	private void ButtonClick()
	{
		ShopModel.Instance.OpenItemInfo = ItemInfo;
		EventSystem.Instance.Emit(EEventName.OpenItemInfo);
	}

	public ShopItem()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
	}
}
