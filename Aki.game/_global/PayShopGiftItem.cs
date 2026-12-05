using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PayShopGiftItem : GridProxyAbstract<PayShopGoods>
{
	private class EPayShopGiftItemDefine
	{
		public const int Toggle = 0;

		public const int GiftIcon = 1;

		public const int GiftQuality = 2;

		public const int GiftName = 3;

		public const int TipsText = 4;

		public const int CurrencyIcon = 5;

		public const int CurrencyNowPrice = 6;

		public const int CurrencyOriginalPrice = 7;

		public const int DiscountTimeItem = 8;

		public const int DiscountTimeIconItem = 9;

		public const int DiscountTimeText = 10;

		public const int SellTimeText = 11;

		public const int SellTimeItem = 12;

		public const int TipsButton = 13;
	}

	private const float SOLDOUT_ALPHA = 0.6f;

	protected PayShopGoods? Data;

	protected TimerHandle? SellTimerId;

	protected TimerHandle? DiscountTimerId;

	protected Action<int>? ToggleFunction;

	private UUIText? DebugText;

	private bool IsAddEvent;

	private int HelpId;

	private readonly EQualityPathType QualityPathType;

	private EUiViewName? BelongViewName;

	private int DebugTextLoadId = LguiResourceManager.Instance.InvalidId;

	public PayShopGiftItem(EQualityPathType qualityPathType, UUIItem? uiItem = null)
	{
		QualityPathType = qualityPathType;
		if (uiItem != null)
		{
			CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
		}
	}

	protected override void OnRegisterComponent()
	{
		int num = 14;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIText));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIText));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIItem));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIText));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(ToggleClick));
		num++;
		span2[num] = (13, new Action(TipsClick));
		BtnBindInfo = list2;
	}

	private void ToggleClick(EToggleState toggleState)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(0).SetToggleState((EToggleState)0, false, false, false);
		ToggleFunction(Data.GetGoodsId());
	}

	private void TipsClick()
	{
		HelpController.Instance.OpenHelpById(HelpId);
	}

	protected override void OnStart()
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(false);
	}

	protected void AddEventListener()
	{
		if (!IsAddEvent)
		{
			IsAddEvent = true;
			EventSystem.Instance.Add<int>(EEventName.OnPlayerCurrencyChange, RefreshPrice);
		}
	}

	protected void RemoveEventListener()
	{
		if (IsAddEvent)
		{
			IsAddEvent = false;
			EventSystem.Instance.Remove(EEventName.OnPlayerCurrencyChange, (Delegate)new Action<int>(RefreshPrice));
		}
	}

	private void RefreshPrice(int itemId)
	{
		PayShopGoodsData goodsData = Data.GetGoodsData();
		if (!goodsData.IsDirect() && goodsData.Price.Id == itemId)
		{
			SetPrice();
		}
	}

	public void SetBelongViewName(EUiViewName viewName)
	{
		BelongViewName = viewName;
	}

	public void Refresh(PayShopGoods data)
	{
		AddEventListener();
		RefreshGiftItem(data);
	}

	public void RefreshGiftItem(PayShopGoods data)
	{
		Data = data;
		RefreshState();
	}

	public override void Clear()
	{
		RemoveEventListener();
		RemoveSellTimer();
		RemoveDiscountTimer();
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
		RemoveSellTimer();
		RemoveDiscountTimer();
		LguiResourceManager.Instance.CancelLoadPrefab(DebugTextLoadId);
	}

	protected void RefreshState()
	{
		CSharpScript.Game.Module.PayShop.IItemData itemData = Data.GetItemData();
		SetQuality(itemData.Quality);
		SetIcon();
		SetTips();
		SetPrice();
		SetDiscountTime();
		SetSellTime();
		SetName(itemData.Name);
		ShowDebugText();
	}

	protected void SetQuality(int quality)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		QualityInfo value = ItemConfig.Instance.GetQualityConfig(quality).Value;
		string path = value.PayShopTexture;
		if (QualityPathType == EQualityPathType.PathType2)
		{
			path = value.NewPayShopTexture;
		}
		SetTextureByPath(path, GetTexture(2));
	}

	protected void SetIcon()
	{
		UUITexture texture = GetTexture(1);
		SetItemIcon(texture, Data.GetItemData().ItemId, BelongViewName);
	}

	protected void SetTips()
	{
		RootItem.SetAlpha(1f);
		UUIText text = GetText(4);
		if (Data.IsLocked())
		{
			string conditionTextId = Data.GetConditionTextId();
			LguiUtil.Instance.SetLocalTextNew(text, conditionTextId);
			((UUIItem)text).SetUIActive(true);
			RootItem.SetAlpha(0.6f);
			return;
		}
		if (!Data.IsLimitGoods())
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		if (Data.IsSoldOut())
		{
			LguiUtil.Instance.SetLocalText(text, "SoldoutText");
			RootItem.SetAlpha(0.6f);
		}
		else
		{
			IRemainingData remainingData = Data.GetRemainingData();
			LguiUtil.Instance.SetLocalText(text, remainingData.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(remainingData.Count));
		}
	}

	protected void SetPrice()
	{
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(7);
		UUITexture texture = GetTexture(5);
		UUIText text2 = GetText(6);
		if (Data.IsDirect())
		{
			((UUIItem)text).SetUIActive(false);
			((UUIItem)texture).SetUIActive(false);
			string directPriceText = Data.GetDirectPriceText();
			text2.SetText(directPriceText, true);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		IPriceData priceData = Data.GetPriceData();
		if (!priceData.OriginalPrice.HasValue)
		{
			((UUIItem)text).SetUIActive(false);
		}
		else
		{
			((UUIItem)text).SetUIActive(true);
			text.SetText("<s>" + priceData.OriginalPrice + "</s>", true);
		}
		text2.SetText(priceData.NowPrice.ToString(), true);
		bool flag = priceData.OwnNumber() < priceData.NowPrice;
		Nullable val = ((UUIItem)text2).changeColor;
		((UUIItem)text2).SetChangeColor(flag, ref val);
		SetItemIcon(texture, priceData.CurrencyId);
	}

	protected void SetDiscountTime()
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Expected Obj, but got Unknown
		RemoveDiscountTimer();
		UUIItem item = GetItem(8);
		UUIText text = GetText(10);
		UUIItem item2 = GetItem(9);
		if (!Data.HasDiscount())
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		bool flag = Data.IsPermanentDiscount();
		item2.SetUIActive(!flag);
		text.SetText("-" + Data.GetDiscount() + "%", true);
		if (!flag)
		{
			IRemainTime discountRemainTime = Data.GetDiscountRemainTime();
			DiscountTimerId = TimerSystem.RealTimeInstance.Delay((TTimerAction)RefreshDiscountTime, (float)discountRemainTime.RemainingTime * 1000f, (Stat)null, (string)null, true, 1f);
		}
	}

	private void RefreshDiscountTime(float _)
	{
		DiscountTimerId = null;
		SetDiscountTime();
		if (!Data.HasDiscount())
		{
			SetPrice();
			EventSystem.Instance.Emit(EEventName.GoodsRefreshDiscountTime, Data.GetGoodsId());
		}
	}

	protected void SetSellTime()
	{
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Expected Obj, but got Unknown
		RemoveSellTimer();
		UUIItem item = GetItem(12);
		if (Data.IsPermanentSell())
		{
			item.SetUIActive(false);
		}
		else
		{
			if (!Data.InSellTime())
			{
				return;
			}
			IPayShowCountDownRemainTime endTimeRemainData = Data.GetEndTimeRemainData();
			UUIText text = GetText(11);
			item.SetUIActive(true);
			if (endTimeRemainData is PayShowCountDownRemainTime<string> val)
			{
				text.SetText(val.Value, true);
				return;
			}
			IRemainTime val2 = (IRemainTime)(object)((endTimeRemainData is IRemainTime) ? endTimeRemainData : null);
			if (val2 != null)
			{
				LguiUtil.Instance.SetLocalText(text, val2.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.TimeValue));
				SellTimerId = TimerSystem.RealTimeInstance.Delay((TTimerAction)((float _) =>
				{
					SellTimerId = null;
					SetSellTime();
				}), (float)val2.RemainingTime * 1000f, (Stat)null, (string)null, true, 1f);
			}
		}
	}

	protected void SetName(string name)
	{
		UUIText text = GetText(3);
		PayShopGoodsData goodsData = Data.GetGoodsData();
		if (goodsData.ItemCount > 1)
		{
			TableTextArgNew tableTextArgNew = new TableTextArgNew(name);
			LguiUtil.Instance.SetLocalText(text, "GoodsName", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { tableTextArgNew, goodsData.ItemCount }));
		}
		else
		{
			text.ShowTextNew(name);
		}
	}

	protected void ShowDebugText()
	{
		if (!GlobalData.IsPlayInEditor)
		{
			return;
		}
		if (DebugText == null)
		{
			LguiResourceManager.Instance.CancelLoadPrefab(DebugTextLoadId);
			DebugTextLoadId = LguiResourceManager.Instance.LoadPrefabByResourceId("UiItem_DebugText_Prefab", RootItem, (AActor? actor, string str, ELguiLoadResultType ELguiLoadResultType) =>
			{
				//IL_0012: Unknown result type (might be due to invalid IL or missing references)
				//IL_0017: Unknown result type (might be due to invalid IL or missing references)
				DebugTextLoadId = LguiResourceManager.Instance.InvalidId;
				UActorComponent componentByClass = actor.GetComponentByClass(TSubclassOf<UActorComponent>.op_Implicit(UUIText.StaticClass()));
				DebugText = (UUIText?)(object)((componentByClass is UUIText) ? componentByClass : null);
				UUIText? debugText2 = DebugText;
				if (debugText2 != null)
				{
					debugText2.SetText(Data.GetGoodsId().ToString(), true);
				}
			});
		}
		else
		{
			UUIText? debugText = DebugText;
			if (debugText != null)
			{
				debugText.SetText(Data.GetGoodsId().ToString(), true);
			}
		}
	}

	protected void RemoveSellTimer()
	{
		if (SellTimerId != null)
		{
			TimerSystem.RealTimeInstance.Remove(SellTimerId);
			SellTimerId = null;
		}
	}

	protected void RemoveDiscountTimer()
	{
		if (DiscountTimerId != null)
		{
			TimerSystem.RealTimeInstance.Remove(DiscountTimerId);
			DiscountTimerId = null;
		}
	}

	public void SetToggleFunction(Action<int> callBack)
	{
		ToggleFunction = callBack;
	}

	public void SetTipsIdAndShowTipsButton(int helpId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		((ULGUIBehaviour)GetButton(13)).RootUIComp.Get().SetUIActive(true);
		HelpId = helpId;
	}
}
