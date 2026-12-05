using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class PayShopItem : GridProxyAbstract<IPayShopUnionData>
{
	private enum EComponents
	{
		BaseItem,
		DiscountItem,
		DiscountText,
		DiscountLabelSprite,
		DiscountLabelItem,
		BuyLimitTimeItem,
		BuyLimitTimeText,
		ReSellText,
		BuyButton,
		ReUpTimeItem,
		ReUpTimeText,
		LabelText,
		LeftTopItem,
		SoldOutItem,
		SoldOutText,
		WarnItem,
		WarnText,
		NewFlagItem,
		ItemTagPanel,
		ItemTagPanelTopRight,
		SpriteTimeBg,
		SpriteTimeIcon
	}

	private enum ELimitTimePanelStyle
	{
		None = -1,
		Normal,
		ShowTimePreview
	}

	private static readonly IReadOnlyDictionary<ELimitTimePanelStyle, string> LimitTimePanelBgColorMap = new Dictionary<ELimitTimePanelStyle, string>
	{
		{
			ELimitTimePanelStyle.Normal,
			"111616FF"
		},
		{
			ELimitTimePanelStyle.ShowTimePreview,
			"BF5F64FF"
		}
	};

	private bool CurrentBuyLimitItemState;

	private ELimitTimePanelStyle CurrentLimitTimePanelStyle = ELimitTimePanelStyle.None;

	private bool CurrentDiscountItemState;

	private PayShopGoods? Data;

	private PayShopItemBase? PayShopItemBase;

	private bool DiscountLabelShowState;

	private int CurrentLabelId;

	private bool CurrentResellTextState;

	private string CurrentReSellText = "";

	private int CurrentDiscountValue;

	private bool CurrentBuyButtonSelfInteractiveState;

	private bool CurrentWarnState;

	private bool CurrentRecommendTagItemState;

	private PayShopRoleRoundIconItem? RoleRoundIconItem;

	private bool CurrentRoleRoundIconState;

	private string CurrentRoleRoundIconPath = "";

	private bool ForceHideResellText;

	private bool ForceDisableSelfInteractive;

	private bool ForceHideReUpState;

	private bool LeftTopState = true;

	private bool PackageDiscountState;

	private Action<PayShopItem, PayShopGoods>? ButtonExtraFunction;

	private PayShopExchangeExtraData? ExchangeExtraData;

	private UiPanelBase? RecommendTagItem;

	private CumulativePayShopContentPanel? CumulativePayShopContentPanel;

	protected override void OnRegisterComponent()
	{
		int num = 22;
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
		num2++;
		span[num2] = (18, typeof(UUIItem));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUISprite));
		num2++;
		span[num2] = (21, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (8, new Action(OnClickItem));
		BtnBindInfo = list2;
	}

	public void HideExchangePopViewElement()
	{
		SetRaycastState(state: false);
		SetDownPriceShowState(state: false);
		SetForceHideReUpTextState(state: true);
		SetResellShowState(state: true);
		SetDisableSelfInteractiveState(state: true);
		SetLeftTimeTextShowState(state: false);
		SetRedDotState(state: false);
	}

	public void HidePackageViewElement()
	{
		SetRaycastState(state: false);
		SetForceHideReUpTextState(state: true);
		SetResellShowState(state: true);
		SetDisableSelfInteractiveState(state: true);
		SetLeftTimeTextShowState(state: false);
		PayShopItemBase.SetDownPriceOnlyShow(state: true);
		SetRedDotState(state: false);
	}

	public void SetRaycastState(bool state)
	{
		RootItem.SetRaycastTarget(state);
		PayShopItemBase.GetRootItem().SetRaycastTarget(state);
		((UUISelectableComponent)GetButton(8)).SetCanClickWhenDisable(state);
	}

	public void SetResellShowState(bool state)
	{
		ForceHideResellText = state;
	}

	public void SetDisableSelfInteractiveState(bool state)
	{
		ForceDisableSelfInteractive = state;
	}

	public void SetForceHideReUpTextState(bool state)
	{
		ForceHideReUpState = state;
	}

	public void SetDownPriceShowState(bool state)
	{
		PayShopItemBase.SetDownPriceShowState(state);
	}

	private void OnClickItem()
	{
		Log.Instance.Info((ELogModule)65, (ELogAuthor)10, "PayShop:ShopItem 点击商品", new ReadOnlySpan<(string, object)>(("Id", (object)Data.GetGoodsData().Id)));
		PayShopController.Instance.OpenBuyViewByGoodsId(Data, ExchangeExtraData);
		ButtonExtraFunction?.Invoke(this, Data);
	}

	protected override void OnStart()
	{
		GetItem(12).SetUIActive(false);
		PayShopItemBase = new PayShopItemBase(GetItem(0));
		PayShopItemBase.Init();
		CurrentBuyLimitItemState = GetItem(5).bIsUIActive;
		CurrentDiscountItemState = GetItem(1).bIsUIActive;
		DiscountLabelShowState = GetItem(4).bIsUIActive;
		CurrentResellTextState = ((UUIItem)GetText(7)).bIsUIActive;
		CurrentBuyButtonSelfInteractiveState = false;
		CurrentWarnState = false;
		LeftTopState = ((UActorComponent)GetItem(12)).bIsActive;
		((UUISelectableComponent)GetButton(8)).SetCanClickWhenDisable(true);
		SetNewFlagState(state: false);
		AddEventListener();
	}

	private void AddEventListener()
	{
		EventSystem.Instance.Add(EEventName.DiscountShopTimerRefresh, (Action)OnDiscountShopTimerRefresh);
	}

	private void RemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.DiscountShopTimerRefresh, (Action)OnDiscountShopTimerRefresh);
	}

	private void OnDiscountShopTimerRefresh()
	{
		if (Data != null && IsUiActiveInHierarchy())
		{
			bool flag = false;
			if (RefreshDiscount())
			{
				flag = true;
			}
			if (RefreshCountDown())
			{
				flag = true;
			}
			RefreshDiscountLabel();
			RefreshReSellText();
			RefreshDiscountLabelShowState();
			RefreshButtonState();
			RefreshLeftTopItem();
			RefreshRecommendTagItem();
			RefreshCumulativeShopContent();
			RefreshRoleRoundIconItem();
			RefreshWarnState();
			PayShopItemBase.OnTimerRefresh(Data.ConvertToPayShopBaseSt(), isSelected: false, 0);
			if (flag)
			{
				TryEmitRefreshTips();
			}
		}
	}

	public override void Refresh(IPayShopUnionData data, bool isSelected, int gridIndex)
	{
		if (data is PayShopGoods data2)
		{
			Data = data2;
			PayShopItemBase.Refresh(Data.ConvertToPayShopBaseSt(), isSelected, gridIndex);
			ResetView();
			RefreshDiscount();
			RefreshCountDown();
			RefreshDiscountLabel();
			RefreshReSellText();
			RefreshDiscountLabelShowState();
			RefreshButtonState();
			RefreshReUpTimeText();
			RefreshLeftTopItem();
			RefreshRecommendTagItem();
			RefreshCumulativeShopContent();
			RefreshWarnState();
		}
	}

	public void SetNeedShowOnceBuyLimit(bool state)
	{
		PayShopItemBase.SetLeftTimeTextShowOnceBuy(state);
	}

	private void ResetView()
	{
		GetItem(15).SetUIActive(false);
		CurrentWarnState = false;
		CurrentLimitTimePanelStyle = ELimitTimePanelStyle.None;
	}

	private void RefreshWarnState()
	{
		bool flag = !Data.IfCanBuy();
		if (flag)
		{
			if (Data.GetCantBuyReason() == PayShopDefine.EPayShopCantBuyReason.NotInSellTime)
			{
				flag = false;
			}
			if (ForceDisableSelfInteractive)
			{
				flag = false;
			}
		}
		if (CurrentWarnState != flag)
		{
			UUIItem? item = GetItem(15);
			UUIText text = GetText(16);
			CurrentWarnState = flag;
			item.SetUIActive(flag);
			if (flag)
			{
				text.SetText(Data.GetConditionLimitText(), true);
			}
		}
	}

	private void RefreshButtonState()
	{
		bool flag = Data.IsSoldOut();
		bool flag2 = Data.IsLimitGoods() & flag;
		if (flag2 && ForceDisableSelfInteractive)
		{
			flag2 = false;
		}
		if (CurrentBuyButtonSelfInteractiveState == flag2)
		{
			return;
		}
		CurrentBuyButtonSelfInteractiveState = flag2;
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(flag2);
		}
		if (flag)
		{
			UUIText? text = GetText(14);
			if (text != null)
			{
				text.SetText(Data.GetDownTipsText(), true);
			}
		}
	}

	private void RefreshDiscountLabelShowState()
	{
		int discountLabel = Data.GetDiscountLabel();
		bool flag = false;
		flag = discountLabel > 0 && (Data.InLabelShowTime() || (Data.InLabelShowTime() && false));
		if (DiscountLabelShowState != flag)
		{
			GetItem(4).SetUIActive(flag);
			DiscountLabelShowState = flag;
		}
	}

	private void RefreshLeftTopItem()
	{
		bool ifShowRecommendTag = Data.GetIfShowRecommendTag();
		bool flag = (DiscountLabelShowState || CurrentDiscountItemState) | ifShowRecommendTag;
		if (LeftTopState != flag)
		{
			LeftTopState = flag;
			GetItem(12).SetUIActive(flag);
		}
	}

	private void RefreshRecommendTagItem()
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		CurrentRecommendTagItemState = Data.GetIfShowRecommendTag();
		if (CurrentRecommendTagItemState && RecommendTagItem == null)
		{
			RecommendTagItem = new UiPanelBase();
			UniTaskExtensions.ContinueWith(RecommendTagItem.CreateThenShowByResourceIdAsync("UiItem_ItemBaseC1Recommend", GetItem(18)), (Action)(() =>
			{
				UiPanelBase? recommendTagItem2 = RecommendTagItem;
				if (recommendTagItem2 != null)
				{
					UUIItem? rootItem2 = recommendTagItem2.GetRootItem();
					if (rootItem2 != null)
					{
						rootItem2.SetUIActive(CurrentRecommendTagItemState);
					}
				}
			}));
		}
		UiPanelBase? recommendTagItem = RecommendTagItem;
		if (recommendTagItem != null)
		{
			UUIItem? rootItem = recommendTagItem.GetRootItem();
			if (rootItem != null)
			{
				rootItem.SetUIActive(CurrentRecommendTagItemState);
			}
		}
	}

	private void RefreshCumulativeShopContent()
	{
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (!PayShopDefine.PayShopCumulativeTabTypeSet.Contains(Data.PayShopId))
		{
			return;
		}
		int itemConfigId = Data.GetItemData().ItemId;
		AActor owner = ((UActorComponent)GetItem(19)).GetOwner();
		if (owner == null)
		{
			return;
		}
		if (CumulativePayShopContentPanel == null)
		{
			CumulativePayShopContentPanel panel = new CumulativePayShopContentPanel();
			CumulativePayShopContentPanel = panel;
			UniTaskExtensions.ContinueWith(panel.CreateByActorAsync(owner), (Action)(() =>
			{
				panel.SetUiActive(visibility: true);
				panel.RefreshCheckButtonVisibility(itemConfigId);
			}));
		}
		else
		{
			CumulativePayShopContentPanel.RefreshCheckButtonVisibility(itemConfigId);
		}
	}

	private void RefreshRoleRoundIconItem()
	{
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0114: Unknown result type (might be due to invalid IL or missing references)
		//IL_017d: Unknown result type (might be due to invalid IL or missing references)
		//IL_018e: Unknown result type (might be due to invalid IL or missing references)
		int itemId = Data.GetItemData().ItemId;
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId);
		bool flag = PayShopDefine.PayShopNeedOrnamentRoleIconShopSet.Contains(Data.PayShopId);
		CurrentRoleRoundIconState = flag && itemDataTypeByConfigId == InventoryDefine.EItemDataType.OrnamentItem;
		if (!CurrentRoleRoundIconState)
		{
			CurrentRoleRoundIconPath = "";
			RoleRoundIconItem?.SetUiActive(visibility: false);
			return;
		}
		int[] array = RoleOrnamentModel.Instance.GetRoleOrnamentData(itemId)?.GetRoleSkinIds();
		int num = ((array != null && array.Length != 0) ? array[0] : 0);
		if (num == 0)
		{
			CurrentRoleRoundIconPath = "";
			RoleRoundIconItem?.SetUiActive(visibility: false);
			return;
		}
		Nullable roleSkinConfig = SkinConfig.Instance.GetRoleSkinConfig(num);
		int num2;
		if (!roleSkinConfig.HasValue)
		{
			num2 = 0;
		}
		else
		{
			RoleSkin valueOrDefault = roleSkinConfig.GetValueOrDefault();
			num2 = valueOrDefault.RoleId;
		}
		int num3 = num2;
		Nullable val = ((num3 > 0) ? RoleConfig.Instance.GetRoleConfig(num3) : ((Nullable)null));
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleInfo valueOrDefault2 = val.GetValueOrDefault();
			obj = valueOrDefault2.RoleHeadIconCircle;
		}
		if (obj == null)
		{
			obj = "";
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			CurrentRoleRoundIconPath = "";
			RoleRoundIconItem?.SetUiActive(visibility: false);
			return;
		}
		if (CurrentRoleRoundIconState && RoleRoundIconItem == null)
		{
			RoleRoundIconItem = new PayShopRoleRoundIconItem();
			UniTaskExtensions.ContinueWith(RoleRoundIconItem.CreateThenShowByResourceIdAsync("UiItem_ItemBaseC1Head", GetItem(19)), (Action)RefreshRoleRoundIconItem);
			return;
		}
		RoleRoundIconItem?.SetUiActive(CurrentRoleRoundIconState);
		if (CurrentRoleRoundIconPath != text)
		{
			CurrentRoleRoundIconPath = text;
			RoleRoundIconItem?.SetIconByPath(text);
		}
	}

	private void RefreshDiscountLabel()
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		int discountLabel = Data.GetDiscountLabel();
		if (discountLabel <= 0 || !Data.InLabelShowTime() || CurrentLabelId == discountLabel)
		{
			return;
		}
		CurrentLabelId = discountLabel;
		string tempText = PayShopConfig.Instance.GetShopDiscountLabel(discountLabel);
		if (PayShopDefine.payGiftRoutedShopSet.Contains(Data.PayShopId))
		{
			GetItem(4).SetUIActive(false);
			PayShopTagItem tagItem = new PayShopTagItem();
			string valueOrDefault = PayShopDefine.payShopTagTypeToResourceId.GetValueOrDefault((PayShopDefine.EPayShopTagType)discountLabel);
			UniTaskExtensions.ContinueWith(tagItem.CreateThenShowByResourceIdAsync(valueOrDefault, GetItem(18)), (Action)(() =>
			{
				tagItem.SetTextByTextId(tempText);
			}));
		}
		else
		{
			GetText(11).ShowTextNew(tempText);
		}
	}

	private bool RefreshCountDown()
	{
		//IL_016a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		if (Data.IsShowTimePreview())
		{
			bool result = !CurrentBuyLimitItemState;
			if (!CurrentBuyLimitItemState)
			{
				GetItem(5).SetUIActive(true);
				CurrentBuyLimitItemState = true;
			}
			SetLimitTimePanelStyle(isShowTimePreview: true);
			PayShopGoodsData goodsData = Data.GetGoodsData();
			string text = TimeUtil.Instance.GetDataFromTimeStamp(goodsData.BeginTime).ToString("MM.dd");
			string text2 = TimeUtil.Instance.GetDataFromTimeStamp(goodsData.EndTime).ToString("MM.dd");
			GetText(6).SetText(StringUtils.Format("{0} ~ {1}", new string[2] { text, text2 }), true);
			return result;
		}
		(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = Data.GetCountDownData();
		bool result2 = false;
		if (countDownData.Item3 == 0.0)
		{
			if (CurrentBuyLimitItemState)
			{
				GetItem(5).SetUIActive(false);
				CurrentBuyLimitItemState = false;
				result2 = true;
			}
			return result2;
		}
		IPayShowCountDownRemainTime val = countDownData.Item2;
		var (ePayCountTimeType, _, _) = countDownData;
		if (ForceHideResellText)
		{
			val = null;
		}
		if (val != null && ePayCountTimeType != EPayCountTimeType.Resell)
		{
			if (!CurrentBuyLimitItemState)
			{
				GetItem(5).SetUIActive(true);
				CurrentBuyLimitItemState = true;
				result2 = true;
			}
			SetLimitTimePanelStyle(isShowTimePreview: false);
			UUIText text3 = GetText(6);
			if (val is PayShowCountDownRemainTime<string> val2)
			{
				text3.SetText(val2.Value, true);
				return result2;
			}
			LguiUtil.Instance.SetLocalText(text3, ((IRemainTime)val).TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(((IRemainTime)val).TimeValue));
		}
		else if (CurrentBuyLimitItemState)
		{
			GetItem(5).SetUIActive(false);
			CurrentBuyLimitItemState = false;
			result2 = true;
		}
		return result2;
	}

	private void SetLimitTimePanelStyle(bool isShowTimePreview)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		ELimitTimePanelStyle eLimitTimePanelStyle = (isShowTimePreview ? ELimitTimePanelStyle.ShowTimePreview : ELimitTimePanelStyle.Normal);
		if (CurrentLimitTimePanelStyle != eLimitTimePanelStyle)
		{
			CurrentLimitTimePanelStyle = eLimitTimePanelStyle;
			if (LimitTimePanelBgColorMap.TryGetValue(eLimitTimePanelStyle, out string value))
			{
				((UUIItem)GetSprite(20)).SetColor(FColor.FromHex(value));
			}
			string resourceId = (isShowTimePreview ? "SP_ShopTimeIcon1" : "SP_ShopTimeIcon");
			string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
			SetSpriteByPath(resourcePath, GetSprite(21), setSize: false);
		}
	}

	private void RefreshReSellText()
	{
		string resellText = Data.GetResellText();
		bool flag = !StringUtils.IsEmpty(resellText);
		if (ForceHideResellText)
		{
			flag = false;
		}
		if (CurrentReSellText != resellText)
		{
			CurrentReSellText = resellText;
			if (flag)
			{
				string textById = TextConfig.Instance.GetTextById(resellText);
				GetText(7).SetText(textById, true);
			}
		}
		if (CurrentResellTextState != flag)
		{
			CurrentResellTextState = flag;
			((UUIItem)GetText(7)).SetUIActive(flag);
		}
	}

	private bool RefreshDiscount()
	{
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		UUIItem item = GetItem(1);
		bool flag = Data.HasDiscount();
		if (flag && PayShopDefine.payGiftRoutedShopSet.Contains(Data.PayShopId))
		{
			if (item != null)
			{
				item.SetUIActive(false);
			}
			bool flag2 = Data.GetDiscountLabel() != 0;
			if (!PackageDiscountState && !flag2)
			{
				PayShopTagItem discountNewItem = new PayShopTagItem();
				UniTaskExtensions.ContinueWith(discountNewItem.CreateThenShowByResourceIdAsync("ShopItemDiscountLabel", GetItem(12)), (Action)(() =>
				{
					int discountNew = Data.GetDiscountNew();
					discountNewItem.SetText(StringUtils.Format("+{0}%", new string[1] { discountNew.ToString() }));
				}));
				PackageDiscountState = true;
			}
			return false;
		}
		bool result = false;
		if (CurrentDiscountItemState != flag)
		{
			item.SetUIActive(flag);
			CurrentDiscountItemState = flag;
			result = true;
		}
		if (CurrentDiscountItemState)
		{
			int discount = Data.GetDiscount();
			if (discount != CurrentDiscountValue)
			{
				CurrentDiscountValue = discount;
				GetText(2).SetText(StringUtils.Format("-{0}%", new string[1] { discount.ToString() }), true);
				result = true;
			}
		}
		return result;
	}

	private void RefreshReUpTimeText()
	{
		if (ForceHideReUpState)
		{
			GetItem(5).SetUIActive(false);
		}
		else
		{
			if (CurrentBuyLimitItemState)
			{
				return;
			}
			(EPayCountTimeType, IPayShowCountDownRemainTime, double) countDownData = Data.GetCountDownData();
			if (countDownData.Item1 == EPayCountTimeType.Resell)
			{
				IPayShowCountDownRemainTime item = countDownData.Item2;
				GetItem(5).SetUIActive(true);
				PayShopItemBase.SetLeftTimeTextShowState(state: false);
				SetLimitTimePanelStyle(isShowTimePreview: false);
				UUIText text = GetText(6);
				if (item is PayShowCountDownRemainTime<string> val)
				{
					text.SetText(val.Value, true);
				}
				else
				{
					LguiUtil.Instance.SetLocalText(text, ((PayShowCountDownRemainTime<IRemainTime>)(object)item).Value.TextId, new _003C_003Ez__ReadOnlySingleElementList<object>(((PayShowCountDownRemainTime<IRemainTime>)(object)item).Value.TimeValue));
				}
			}
			else
			{
				GetItem(5).SetUIActive(false);
				PayShopItemBase.SetLeftTimeTextShowState(state: true);
			}
		}
	}

	public void SetLeftTimeTextShowState(bool state)
	{
		PayShopItemBase.SetLeftTimeTextShowState(state);
	}

	public void SetNameTextShowState(bool state)
	{
		PayShopItemBase.SetNameTextShowState(state);
	}

	public void SetRedDotState(bool state)
	{
		PayShopItemBase.RefreshRedDotState = state;
		PayShopItemBase.SetRedDotVisible(state);
	}

	public void SetNewFlagState(bool state)
	{
		GetItem(17).SetUIActive(state);
	}

	public void SetExchangeExtraData(PayShopExchangeExtraData extraData)
	{
		ExchangeExtraData = extraData;
	}

	public void SetExtraFunction(Action<PayShopItem, PayShopGoods> buttonExtraFunction)
	{
		ButtonExtraFunction = buttonExtraFunction;
	}

	protected void TryEmitRefreshTips()
	{
		PayShopController.Instance.ClosePayShopGoodDetailPopView();
		if (!ConfirmBoxController.Instance.CheckIsConfirmBoxOpen())
		{
			EventSystem.Instance.Emit(EEventName.RefreshPayShop, (int)Data.PayShopId, p2: true);
		}
	}

	protected override void OnBeforeDestroy()
	{
		RemoveEventListener();
	}
}
