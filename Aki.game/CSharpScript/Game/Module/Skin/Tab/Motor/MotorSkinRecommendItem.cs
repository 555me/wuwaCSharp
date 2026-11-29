using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.Skin.Tab.Motor;

public class MotorSkinRecommendItem : UiPanelBase
{
	private enum EComponent
	{
		RewardHorizontalLayout,
		RewardItem,
		TimeText,
		SkinNameText,
		SkinSubNameText,
		NowPrice,
		BeforePrice,
		BuyButton,
		HaveItem,
		BuyItemIcon,
		TimeLimitBg,
		TimeLimitItem,
		ItemCoupon,
		TextCouponDiscount,
		TextureCouponIcon,
		TotalTopUpTagRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__7 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public MotorSkinRecommendItem _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0068: Unknown result type (might be due to invalid IL or missing references)
			//IL_006d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Unknown result type (might be due to invalid IL or missing references)
			//IL_0035: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_003d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0051: Unknown result type (might be due to invalid IL or missing references)
			//IL_0052: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			MotorSkinRecommendItem motorSkinRecommendItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					motorSkinRecommendItem.TotalTopUpTagItem = new TotalTopUpPayAdditiveTagItem();
					UniTask val = motorSkinRecommendItem.TotalTopUpTagItem.CreateByResourceIdAsync("UiItem_CumulativeRechargeScoreTag", motorSkinRecommendItem.GetItem(15));
					val2 = val.GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__7>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private ShopMotorSkinData? CurrentRoleSkinData;

	private PayShopRecommendData? RecommendData;

	private GenericLayout<SkinRewardItemGrid, SkinRewardData>? ItemLayout;

	private TotalTopUpPayAdditiveTagItem? TotalTopUpTagItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIHorizontalLayout)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIButtonComponent)),
			(8, typeof(UUIItem)),
			(9, typeof(UUITexture)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIText)),
			(14, typeof(UUITexture)),
			(15, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (7, new Action(OnClickBuyButton)) };
	}

	private void OnClickBuyButton()
	{
		MotorSkinBuyDetailViewData motorSkinBuyDetailViewData = MotorSkinBuyDetailViewData.Create(new List<ShopMotorSkinData> { CurrentRoleSkinData });
		motorSkinBuyDetailViewData.SetIndex(0);
		motorSkinBuyDetailViewData.SetPreviewTitle("MotorSkinShopTitle_Text");
		UiManager.Instance.OpenView(EUiViewName.MotorSkinBuyDetailView, motorSkinBuyDetailViewData);
		OnClickRecommendSkinButtonLogEvent onClickRecommendSkinButtonLogEvent = new OnClickRecommendSkinButtonLogEvent();
		onClickRecommendSkinButtonLogEvent.i_operation_type = 1;
		LogReportController.Instance.LogReport(onClickRecommendSkinButtonLogEvent);
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__7))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__7 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__7>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	protected override void OnStart()
	{
		ItemLayout = new GenericLayout<SkinRewardItemGrid, SkinRewardData>((UUILayoutBase)(object)GetHorizontalLayout(0), InitGridItem);
	}

	private SkinRewardItemGrid InitGridItem()
	{
		return new SkinRewardItemGrid
		{
			OnClickRecommendSkinButtonCallback = (int itemId) =>
			{
				OnClickRecommendSkinButtonLogEvent logData = new OnClickRecommendSkinButtonLogEvent
				{
					i_operation_type = 0,
					i_item_id = itemId
				};
				LogReportController.Instance.LogReport(logData);
			}
		};
	}

	public void Refresh(int recommendId)
	{
		RecommendData = PayShopModel.Instance.GetRecommendDataById(recommendId);
		PayShopGoods payShopGoodsById = PayGiftModel.Instance.GetPayShopGoodsById(RecommendData.RecommendId);
		if (payShopGoodsById != null)
		{
			CurrentRoleSkinData = ShopMotorSkinData.Create(payShopGoodsById);
			TotalTopUpTagItem?.RefreshByGoodsId(payShopGoodsById.GetGoodsId());
		}
		else
		{
			Log.Instance.Error((ELogModule)67, (ELogAuthor)5, "PayShopData is null", new ReadOnlySpan<(string, object)>(("id", (object)recommendId)));
		}
		RefreshView();
	}

	private void RefreshView()
	{
		RefreshTimeText(CurrentRoleSkinData);
		RefreshSkinName(CurrentRoleSkinData);
		RefreshSubName(CurrentRoleSkinData);
		RefreshBuyItemIcon(CurrentRoleSkinData);
		RefreshSourcePriceText(CurrentRoleSkinData);
		RefreshNowPriceText(CurrentRoleSkinData);
		RefreshBuyButtonState(CurrentRoleSkinData);
		RefreshHaveItem(CurrentRoleSkinData);
		RefreshLayout(CurrentRoleSkinData);
		RefreshCouponDiscount(CurrentRoleSkinData);
	}

	private void RefreshTimeText(ShopMotorSkinData? data)
	{
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			UUIText? text = GetText(2);
			if (text != null)
			{
				text.SetText("", true);
			}
			UUIItem? item = GetItem(10);
			if (item != null)
			{
				item.SetUIActive(false);
			}
			UUIItem? item2 = GetItem(11);
			if (item2 != null)
			{
				item2.SetUIActive(false);
			}
			return;
		}
		object discountTimeData = data.GetDiscountTimeData();
		if (discountTimeData == null)
		{
			((UUIItem)GetText(2)).SetUIActive(false);
			UUIItem? item3 = GetItem(10);
			if (item3 != null)
			{
				item3.SetUIActive(false);
			}
			UUIItem? item4 = GetItem(11);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			return;
		}
		((UUIItem)GetText(2)).SetUIActive(true);
		UUIItem? item5 = GetItem(10);
		if (item5 != null)
		{
			item5.SetUIActive(true);
		}
		UUIItem? item6 = GetItem(11);
		if (item6 != null)
		{
			item6.SetUIActive(true);
		}
		UUIText text2 = GetText(2);
		if (discountTimeData is string)
		{
			text2.SetText((string)discountTimeData, true);
		}
		else
		{
			LguiUtil.Instance.SetLocalText(text2, ((IRemainTime)discountTimeData).TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(((IRemainTime)discountTimeData).TimeValue));
		}
	}

	private void RefreshSkinName(ShopMotorSkinData? data)
	{
		if (data == null)
		{
			GetText(3).SetText("", true);
			return;
		}
		string name = data.GetMotorSkinData().GetName();
		LguiUtil.Instance.SetLocalTextNew(GetText(3), name);
	}

	private void RefreshSubName(ShopMotorSkinData? data)
	{
		if (data == null)
		{
			GetText(4).SetText("", true);
			return;
		}
		string name = data.GetMotorSkinData().GetName();
		LguiUtil.Instance.SetLocalTextNew(GetText(4), name);
	}

	private void RefreshBuyItemIcon(ShopMotorSkinData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(9)).SetUIActive(false);
			return;
		}
		bool ifDirect = data.GetIfDirect();
		((UUIItem)GetTexture(9)).SetUIActive(!ifDirect);
		if (!ifDirect)
		{
			IPriceData priceData = data.GetPriceData();
			SetItemIcon(GetTexture(9), priceData.CurrencyId);
		}
	}

	private void RefreshSourcePriceText(ShopMotorSkinData? data)
	{
		if (data == null)
		{
			GetText(6).SetText("", true);
			return;
		}
		if (data.GetIfDirect())
		{
			GetText(6).SetText("", true);
			return;
		}
		int? originalPrice = data.GetPriceData().OriginalPrice;
		if (!originalPrice.HasValue)
		{
			((UUIItem)GetText(6)).SetUIActive(false);
			return;
		}
		((UUIItem)GetText(6)).SetUIActive(true);
		GetText(6).SetText("<s>" + originalPrice.Value + "</s>", true);
	}

	private void RefreshNowPriceText(ShopMotorSkinData? data)
	{
		if (data == null)
		{
			GetText(5).SetText("", true);
		}
		else if (data.GetIfDirect())
		{
			string directPriceText = data.GetDirectPriceText();
			GetText(5).SetText(directPriceText, true);
		}
		else
		{
			int nowPrice = data.GetPriceData().NowPrice;
			GetText(5).SetText(nowPrice.ToString(), true);
		}
	}

	private void RefreshBuyButtonState(ShopMotorSkinData? data)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(false);
			GetItem(15).SetUIActive(false);
		}
		else
		{
			bool ifCanBuy = data.GetIfCanBuy();
			((ULGUIBehaviour)GetButton(7)).RootUIComp.Get().SetUIActive(ifCanBuy);
			GetItem(15).SetUIActive(ifCanBuy);
		}
	}

	private void RefreshHaveItem(ShopMotorSkinData? data)
	{
		if (data == null)
		{
			GetItem(8).SetUIActive(false);
			return;
		}
		bool ifCanBuy = data.GetIfCanBuy();
		GetItem(8).SetUIActive(!ifCanBuy);
	}

	private void RefreshLayout(ShopMotorSkinData? data)
	{
		if (data == null)
		{
			ItemLayout?.SetActive(bActive: false);
			return;
		}
		List<TItem> allReward = data.GetAllReward();
		List<SkinRewardData> list = new List<SkinRewardData>();
		foreach (TItem item in allReward)
		{
			SkinRewardData skinRewardData = new SkinRewardData();
			TItem value = new TItem(new InventoryDefine.GetItemData(item.ItemData.ItemId, item.ItemData.IncId), item.Count);
			skinRewardData.ItemData = value;
			skinRewardData.FinishState = data.GetCurrentGoodsData().IsSoldOut();
			list.Add(skinRewardData);
		}
		ItemLayout?.SetActive(list.Count != 0);
		ItemLayout?.RefreshByData(list);
	}

	private void RefreshCouponDiscount(ShopMotorSkinData? data)
	{
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			GetItem(12).SetUIActive(false);
			return;
		}
		CommonItemData availableCouponItem = data.GetCurrentGoodsData().GetAvailableCouponItem();
		if (availableCouponItem == null)
		{
			GetItem(12).SetUIActive(false);
			return;
		}
		GetItem(12).SetUIActive(true);
		int availableCouponDiscount = data.GetCurrentGoodsData().GetAvailableCouponDiscount();
		GetText(13).SetText((-availableCouponDiscount).ToString(), true);
		UUITexture texture = GetTexture(14);
		ItemInfo value = availableCouponItem.GetConfig().As<ItemInfo>().Value;
		SetTextureByPath(value.IconSmall, texture);
	}
}
