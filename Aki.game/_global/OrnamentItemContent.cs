using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Ornament;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class OrnamentItemContent : GridProxyAbstract<OrnamentItemContentData>
{
	private enum EComponent
	{
		BuyButton,
		RoleTexture,
		TextureWeapon,
		BuyLimitText,
		SubNameText,
		NowPrice,
		BeforePrice,
		DiscountItem,
		DiscountText,
		TimeText,
		BuyItemIcon,
		LimitBuyItem,
		FinishBuyItem,
		NewItem,
		TextureBg,
		TextureTopBg,
		EffectBItem,
		EffectAItem,
		ItemCoupon,
		TextCoupon,
		TextureCoupon,
		ExtraItemRoot,
		TextureExtraReward,
		TextExtraReward,
		ItemDiscountSprite,
		ItemTypeRoot,
		TextureItemType,
		ItemRewardRoot,
		ItemTagRoot
	}

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003COnBeforeStartAsync_003Ed__5 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public OrnamentItemContent _003C_003E4__this;

		private Awaiter _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			//IL_009a: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
			//IL_005c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0061: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_007f: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			OrnamentItemContent ornamentItemContent = _003C_003E4__this;
			try
			{
				Awaiter val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_00b0;
				}
				string text = TotalTopUpController.Instance?.GetCurrentTagResourcesId() ?? "";
				if (!(text == ""))
				{
					ornamentItemContent.TotalTopUpTagItem = new TotalTopUpPayAdditiveTagItem();
					UniTask val2 = ornamentItemContent.TotalTopUpTagItem.CreateByResourceIdAsync(text, ornamentItemContent.GetItem(28));
					val = val2.GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter, _003COnBeforeStartAsync_003Ed__5>(ref val, ref this);
						return;
					}
					goto IL_00b0;
				}
				goto end_IL_000e;
				IL_00b0:
				val.GetResult();
				end_IL_000e:;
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

	private OrnamentItemContentData? CurrentData;

	private ShopRoleOrnamentData? CurrentOrnamentData;

	private TotalTopUpPayAdditiveTagItem? TotalTopUpTagItem;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUITexture)),
			(2, typeof(UUITexture)),
			(3, typeof(UUIText)),
			(4, typeof(UUIText)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIItem)),
			(8, typeof(UUIText)),
			(9, typeof(UUIText)),
			(10, typeof(UUITexture)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem)),
			(14, typeof(UUITexture)),
			(15, typeof(UUITexture)),
			(16, typeof(UUIItem)),
			(17, typeof(UUIItem)),
			(18, typeof(UUIItem)),
			(19, typeof(UUIText)),
			(20, typeof(UUITexture)),
			(21, typeof(UUIItem)),
			(22, typeof(UUITexture)),
			(23, typeof(UUIText)),
			(24, typeof(UUIItem)),
			(25, typeof(UUIItem)),
			(26, typeof(UUIItem)),
			(27, typeof(UUIItem)),
			(28, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (0, new Action(OnClickBuyButton)) };
	}

	[AsyncStateMachine(typeof(_003COnBeforeStartAsync_003Ed__5))]
	protected override UniTask OnBeforeStartAsync()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003COnBeforeStartAsync_003Ed__5 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003COnBeforeStartAsync_003Ed__5>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	private void OnClickBuyButton()
	{
		if (CurrentOrnamentData != null)
		{
			PayShopGoods payShopGoods = CurrentOrnamentData.GetPayShopGoods();
			payShopGoods?.SaveRemindState((long)TimeUtil.Instance.GetServerTime());
			if (CurrentOrnamentData != null)
			{
				RefreshRedDotState(CurrentOrnamentData);
			}
			RoleOrnamentShowViewParams param = new RoleOrnamentShowViewParams
			{
				OrnamentId = CurrentOrnamentData.GetItemId(),
				BuyDetailData = CurrentOrnamentData
			};
			UiManager.Instance.OpenView(EUiViewName.RoleOrnamentShowView, param);
			PayShopController.Instance.SendSkinTabGiftClickLogData(payShopGoods.GetGoodsId(), (int)payShopGoods.PayShopId, payShopGoods.GetGoodsData().TabId, payShopGoods.IfPayGift());
		}
	}

	public override void Refresh(OrnamentItemContentData data, bool isSelected, int gridIndex)
	{
		CurrentData = data;
		CurrentOrnamentData = data.ShopRoleOrnamentData;
		RefreshRoleTexture(CurrentOrnamentData);
		RefreshBuyLimitText(CurrentOrnamentData);
		RefreshSubNameText(CurrentOrnamentData);
		RefreshNowPriceText(CurrentOrnamentData);
		RefreshSourcePriceText(CurrentOrnamentData);
		RefreshDiscountText(CurrentOrnamentData);
		RefreshBuyItemIcon(CurrentOrnamentData);
		RefreshBuyLimitItemState(CurrentOrnamentData);
		RefreshFinishBuyItemState(CurrentOrnamentData);
		RefreshRedDotState(CurrentOrnamentData);
		RefreshDiscountTimeText(CurrentOrnamentData);
		RefreshTextureBg(CurrentOrnamentData);
		RefreshTextureTopBg(CurrentOrnamentData);
		RefreshEffectItem(CurrentOrnamentData);
		RefreshExtraReward(CurrentOrnamentData);
		RefreshCouponItem(CurrentOrnamentData);
		RefreshSellTimeText(CurrentOrnamentData);
		RefreshTotalTopUpTag(CurrentOrnamentData);
	}

	private void RefreshTotalTopUpTag(ShopRoleOrnamentData? data)
	{
		if (TotalTopUpTagItem != null)
		{
			if (data == null || !data.GetIfCanBuy())
			{
				TotalTopUpTagItem.SetUiActive(visibility: false);
			}
			else
			{
				TotalTopUpTagItem.RefreshByGoodsId(data.GetCurrentGoodsData().GetGoodsId());
			}
		}
	}

	private void RefreshEffectItem(ShopRoleOrnamentData data)
	{
		GetItem(17).SetUIActive(false);
		GetItem(16).SetUIActive(false);
	}

	private void RefreshExtraReward(ShopRoleOrnamentData? data)
	{
		UUIItem item = GetItem(21);
		if (data == null)
		{
			item.SetUIActive(false);
			return;
		}
		List<TItem> otherReward = data.GetOtherReward();
		TItem? tItem = ((otherReward.Count > 0) ? new TItem?(otherReward[0]) : ((TItem?)null));
		if (!tItem.HasValue)
		{
			item.SetUIActive(false);
			return;
		}
		int itemId = tItem.Value.ItemData.ItemId;
		int count = tItem.Value.Count;
		GetItem(27).SetUIActive(true);
		item.SetUIActive(true);
		SetItemIcon(GetTexture(22), itemId);
		string text = $"x{count}";
		GetText(23).SetText(text, true);
	}

	private void RefreshRedDotState(ShopRoleOrnamentData data)
	{
		bool ifNeedRemind = data.GetCurrentGoodsData().GetIfNeedRemind();
		GetItem(13).SetUIActive(ifNeedRemind);
	}

	private void RefreshBuyLimitItemState(ShopRoleOrnamentData data)
	{
		bool ifCanBuy = data.GetIfCanBuy();
		GetItem(11).SetUIActive(ifCanBuy);
	}

	private void RefreshFinishBuyItemState(ShopRoleOrnamentData data)
	{
		bool uIActive = !data.GetIfCanBuy();
		GetItem(12).SetUIActive(uIActive);
	}

	private void RefreshRoleTexture(ShopRoleOrnamentData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(1)).SetUIActive(false);
			return;
		}
		string previewTextureInPayShop = data.GetPreviewTextureInPayShop();
		SetTextureByPath(previewTextureInPayShop, GetTexture(1));
	}

	private void RefreshSourcePriceText(ShopRoleOrnamentData? data)
	{
		if (data == null)
		{
			GetText(6).SetText("", true);
			return;
		}
		if (data.GetIfDirect())
		{
			((UUIItem)GetText(6)).SetUIActive(false);
			return;
		}
		int? originalPrice = data.GetPriceData().OriginalPrice;
		if (!originalPrice.HasValue)
		{
			((UUIItem)GetText(6)).SetUIActive(false);
			return;
		}
		((UUIItem)GetText(6)).SetUIActive(true);
		GetText(6).SetText("<s>" + originalPrice + "</s>", true);
	}

	private void RefreshNowPriceText(ShopRoleOrnamentData? data)
	{
		if (data == null)
		{
			GetText(5).SetText("", true);
		}
		else if (data.GetIfDirect())
		{
			GetText(5).SetText(data.GetDirectPriceText(), true);
		}
		else
		{
			GetText(5).SetText(data.GetPriceData().NowPrice.ToString(), true);
		}
	}

	private void RefreshBuyItemIcon(ShopRoleOrnamentData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(10)).SetUIActive(false);
			return;
		}
		bool ifDirect = data.GetIfDirect();
		((UUIItem)GetTexture(10)).SetUIActive(!ifDirect);
		if (!ifDirect)
		{
			IPriceData priceData = data.GetPriceData();
			SetItemIcon(GetTexture(10), priceData.CurrencyId);
		}
	}

	private void RefreshBuyLimitText(ShopRoleOrnamentData data)
	{
		string shopTipsText = data.GetPayShopGoods().GetShopTipsText();
		GetText(3).SetText(shopTipsText, true);
	}

	private void RefreshSubNameText(ShopRoleOrnamentData data)
	{
		string titleName = data.GetTitleName();
		LguiUtil.Instance.SetLocalTextNew(GetText(4), titleName);
	}

	private void RefreshDiscountText(ShopRoleOrnamentData? data)
	{
		if (data == null)
		{
			GetItem(7).SetUIActive(false);
			return;
		}
		string discountText = data.GetDiscountText();
		GetItem(7).SetUIActive(discountText != "");
		GetText(8).SetText(discountText, true);
	}

	private void RefreshTextureBg(ShopRoleOrnamentData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(14)).SetUIActive(false);
			return;
		}
		string resourceId = "T_ShopRoleItemBg";
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(14));
	}

	private void RefreshTextureTopBg(ShopRoleOrnamentData? data)
	{
		if (data == null)
		{
			((UUIItem)GetTexture(15)).SetUIActive(false);
			return;
		}
		string resourceId = "T_ShopRoleItemTopBg";
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		SetTextureByPath(resourcePath, GetTexture(15));
	}

	private void RefreshDiscountTimeText(ShopRoleOrnamentData? data)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (data == null)
		{
			GetItem(7).SetUIActive(false);
			return;
		}
		object discountTimeData = data.GetDiscountTimeData();
		if (discountTimeData == null)
		{
			GetItem(7).SetUIActive(false);
			return;
		}
		GetItem(7).SetUIActive(true);
		UUIText text = GetText(9);
		LguiUtil.Instance.SetLocalText(text, ((IRemainTime)discountTimeData).TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(((IRemainTime)discountTimeData).TimeValue));
	}

	private void RefreshCouponItem(ShopRoleOrnamentData? data)
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(18);
		if (data == null)
		{
			item.SetUIActive(false);
			return;
		}
		CommonItemData availableCouponItem = data.GetCurrentGoodsData().GetAvailableCouponItem();
		if (availableCouponItem == null)
		{
			item.SetUIActive(false);
			return;
		}
		item.SetUIActive(true);
		int availableCouponDiscount = data.GetCurrentGoodsData().GetAvailableCouponDiscount();
		GetText(19).SetText($"-{availableCouponDiscount}", true);
		ItemInfo value = availableCouponItem.GetConfig().As<ItemInfo>().Value;
		SetTextureByPath(value.IconSmall, GetTexture(20));
	}

	private void RefreshSellTimeText(ShopRoleOrnamentData? data)
	{
		UUIText text = GetText(9);
		if (data == null)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		PayShopGoods currentGoodsData = data.GetCurrentGoodsData();
		if (!currentGoodsData.HasDiscount())
		{
			if (!currentGoodsData.InUnPermanentSellTime())
			{
				((UUIItem)text).SetUIActive(false);
				return;
			}
			GetItem(24).SetUIActive(false);
			GetItem(7).SetUIActive(true);
			((UUIItem)text).SetUIActive(true);
			PayShowCountDownRemainTime<string> val = (PayShowCountDownRemainTime<string>)(object)currentGoodsData.GetEndTimeRemainData();
			text.SetText(val.Value, true);
		}
	}
}
