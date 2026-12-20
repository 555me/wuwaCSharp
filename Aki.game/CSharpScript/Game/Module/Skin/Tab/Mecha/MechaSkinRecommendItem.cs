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

namespace CSharpScript.Game.Module.Skin.Tab.Mecha;

public class MechaSkinRecommendItem : UiPanelBase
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

		public MechaSkinRecommendItem _003C_003E4__this;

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
			MechaSkinRecommendItem mechaSkinRecommendItem = _003C_003E4__this;
			try
			{
				Awaiter val2;
				if (num != 0)
				{
					mechaSkinRecommendItem.TotalTopUpTagItem = new TotalTopUpPayAdditiveTagItem();
					UniTask val = mechaSkinRecommendItem.TotalTopUpTagItem.CreateByResourceIdAsync("UiItem_CumulativeRechargeScoreTag", mechaSkinRecommendItem.GetItem(15));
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

	private ShopMechaSkinData? CurrentRoleSkinData;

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
		MechaSkinBuyDetailViewData mechaSkinBuyDetailViewData = MechaSkinBuyDetailViewData.Create(new List<ShopMechaSkinData> { CurrentRoleSkinData });
		mechaSkinBuyDetailViewData.SetIndex(0);
		mechaSkinBuyDetailViewData.SetPreviewTitle("MechaSkinShopTitle_Text");
		UiManager.Instance.OpenView(EUiViewName.MechaSkinBuyDetailView, mechaSkinBuyDetailViewData);
		OnClickRecommendMechaSkinButtonLogEvent onClickRecommendMechaSkinButtonLogEvent = new OnClickRecommendMechaSkinButtonLogEvent();
		onClickRecommendMechaSkinButtonLogEvent.i_operation_type = 1;
		LogReportController.Instance.LogReport(onClickRecommendMechaSkinButtonLogEvent);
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
			OnClickRecommendSkinButtonCallback = (int itemid) =>
			{
				OnClickRecommendMechaSkinButtonLogEvent logData = new OnClickRecommendMechaSkinButtonLogEvent
				{
					i_operation_type = 0,
					i_item_id = itemid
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
			CurrentRoleSkinData = ShopMechaSkinData.Create(payShopGoodsById);
			TotalTopUpTagItem?.RefreshByGoodsId(payShopGoodsById.GetGoodsId());
		}
		else
		{
			Log.Instance.Error((ELogModule)67, (ELogAuthor)109, "PayShopData is null", new ReadOnlySpan<(string, object)>(("id", (object)recommendId)));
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

	private void RefreshTimeText(ShopMechaSkinData data)
	{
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
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = data.GetCurrentGoodsData().GetCountDownData();
		IPayShowCountDownRemainTime item3 = countDownData.Item2;
		if (countDownData.Item3 == 0.0)
		{
			((UUIItem)GetText(2)).SetUIActive(false);
			UUIItem? item4 = GetItem(10);
			if (item4 != null)
			{
				item4.SetUIActive(false);
			}
			UUIItem? item5 = GetItem(11);
			if (item5 != null)
			{
				item5.SetUIActive(false);
			}
			return;
		}
		((UUIItem)GetText(2)).SetUIActive(true);
		UUIItem? item6 = GetItem(10);
		if (item6 != null)
		{
			item6.SetUIActive(true);
		}
		UUIItem? item7 = GetItem(11);
		if (item7 != null)
		{
			item7.SetUIActive(true);
		}
		UUIText text2 = GetText(2);
		if (item3 is PayShowCountDownRemainTime<string> val)
		{
			text2.SetText(val.Value, true);
		}
		else if (item3 is PayShowCountDownRemainTime<IRemainTime> val2)
		{
			LguiUtil.Instance.SetLocalText(text2, val2.Value.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(val2.Value.TimeValue));
		}
	}

	private void RefreshSkinName(ShopMechaSkinData data)
	{
		if (data == null)
		{
			GetText(3).SetText("", true);
			return;
		}
		string titleName = data.GetMechaSkinData().GetTitleName();
		LguiUtil.Instance.SetLocalTextNew(GetText(3), titleName);
	}

	private void RefreshSubName(ShopMechaSkinData? data)
	{
		if (data == null)
		{
			GetText(4).SetText("", true);
			return;
		}
		string subTitle = data.GetMechaSkinData().GetSubTitle();
		LguiUtil.Instance.SetLocalTextNew(GetText(4), subTitle);
	}

	private void RefreshBuyItemIcon(ShopMechaSkinData? data)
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

	private void RefreshSourcePriceText(ShopMechaSkinData? data)
	{
		string text = data?.GetOriginalPriceText() ?? "";
		bool flag = !string.IsNullOrWhiteSpace(text);
		UUIText? text2 = GetText(6);
		((UUIItem)text2).SetUIActive(flag);
		text2.SetText(flag ? ("<s>" + text + "</s>") : "", true);
	}

	private void RefreshNowPriceText(ShopMechaSkinData? data)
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

	private void RefreshBuyButtonState(ShopMechaSkinData? data)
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

	private void RefreshHaveItem(ShopMechaSkinData? data)
	{
		if (data == null)
		{
			GetItem(8).SetUIActive(false);
			return;
		}
		bool ifCanBuy = data.GetIfCanBuy();
		GetItem(8).SetUIActive(!ifCanBuy);
	}

	private void RefreshLayout(ShopMechaSkinData? data)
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

	private void RefreshCouponDiscount(ShopMechaSkinData? data)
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
