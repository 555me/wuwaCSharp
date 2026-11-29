using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PayShopRechargeItem : GridProxyAbstract<IPayShopUnionData>
{
	private class EComponents
	{
		public const int BaseItem = 0;

		public const int GiveItem = 1;

		public const int GiveText = 2;

		public const int DoubleItem = 3;

		public const int DoubleText = 4;

		public const int BuyButton = 5;
	}

	private PayItemData? Data;

	private PayShopItemBase? PayShopItemBase;

	private bool CurrentGiveItemShowState;

	private int CurrentShowGiveCount;

	private bool CurrentDoubleItemShowState;

	private int CurrentSpecialBonusCount;

	protected override void OnRegisterComponent()
	{
		int num = 6;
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
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(OnClickItem));
		BtnBindInfo = list2;
	}

	public void SetRaycastState(bool state)
	{
		RootItem.SetRaycastTarget(state);
		PayShopItemBase.GetRootItem().SetRaycastTarget(state);
	}

	public void SetDownPriceShowState(bool state)
	{
		PayShopItemBase.SetDownPriceShowState(state);
	}

	private void OnClickItem()
	{
		Log.Instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 点击充值", new ReadOnlySpan<(string, object)>(("Id", (object)Data.PayItemId)));
		PayItemController.Instance.SdkPay(Data.PayItemId);
	}

	protected override void OnStart()
	{
		PayShopItemBase = new PayShopItemBase(GetItem(0));
		PayShopItemBase.Init();
		CurrentGiveItemShowState = GetItem(1).bIsUIActive;
		CurrentDoubleItemShowState = GetItem(3).bIsUIActive;
		AddEventListener();
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.DiscountShopTimerRefresh, (Action)OnDiscountShopTimerRefresh);
		EventSystem.Instance.Add(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DiscountShopTimerRefresh, (Action)OnDiscountShopTimerRefresh);
		EventSystem.Instance.Remove(EEventName.OnPayItemSuccess, (Delegate)new Action<PayItemSuccess>(OnPayItemSuccess));
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}

	private void OnPayItemSuccess(PayItemSuccess notify)
	{
		if (notify.PayItemId == Data.PayItemId)
		{
			Data.CanSpecialBonus = false;
			Refresh(Data, isSelected: false, 0);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("订单号", notify.OrderId);
			buffer[1] = ("道具id", notify.ItemId);
			buffer[2] = ("道具数量", notify.ItemCount);
			instance.Info((ELogModule)67, (ELogAuthor)10, "PayShop:ShopItem 充值成功,道具到账", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void OnDiscountShopTimerRefresh()
	{
		if (Data != null)
		{
			RefreshBonus();
			RefreshSpecialBonus();
		}
	}

	public override void Refresh(IPayShopUnionData data, bool isSelected, int gridIndex)
	{
		if (data is PayItemData data2)
		{
			Data = data2;
			PayShopItemBase.Refresh(PayItemModel.Instance.ConvertPayItemDataToPayShopItemBaseSt(Data), isSelected, gridIndex);
			RefreshBonus();
			RefreshSpecialBonus();
		}
	}

	private void RefreshBonus()
	{
		bool flag = false;
		int num = 0;
		if (Data.BonusItemCount > 0 && !Data.CanSpecialBonus)
		{
			flag = true;
			num = Data.BonusItemCount;
		}
		if (CurrentGiveItemShowState != flag)
		{
			CurrentGiveItemShowState = flag;
			GetItem(1).SetUIActive(flag);
		}
		if (CurrentShowGiveCount != num)
		{
			CurrentShowGiveCount = num;
			LguiUtil.Instance.SetLocalText(GetText(2), "DefaultBonus", new _003C_003Ez__ReadOnlySingleElementList<object>(Data.BonusItemCount));
		}
	}

	private void RefreshSpecialBonus()
	{
		bool flag = false;
		int num = 0;
		if (Data.CanSpecialBonus)
		{
			flag = true;
			num = Data.SpecialBonusItemCount;
		}
		if (CurrentDoubleItemShowState != flag)
		{
			CurrentDoubleItemShowState = flag;
			GetItem(3).SetUIActive(flag);
		}
		if (CurrentSpecialBonusCount != num)
		{
			CurrentSpecialBonusCount = num;
			LguiUtil.Instance.SetLocalText(GetText(4), "FirstBonus2", new _003C_003Ez__ReadOnlySingleElementList<object>(Data.SpecialBonusItemCount));
		}
	}
}
