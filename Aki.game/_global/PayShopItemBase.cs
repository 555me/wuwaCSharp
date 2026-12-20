using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class PayShopItemBase : UiPanelBase
{
	private class EComponents
	{
		public const int QualitySprite = 0;

		public const int DownBgSprite = 1;

		public const int Texture = 2;

		public const int TipsButton = 3;

		public const int LeftTimeText = 4;

		public const int NameText = 5;

		public const int PriceItem = 6;

		public const int PriceIcon = 7;

		public const int PriceText = 8;

		public const int SourcePriceText = 9;

		public const int PriceTipsText = 10;

		public const int RedDot = 11;

		public const int RechargeTexture = 12;

		public const int NormalItemBg = 13;

		public const int SpriteFuncBg = 15;
	}

	private PayShopItemBaseSt? Data;

	private readonly UUIItem? SourceItem;

	private bool SetNameState;

	private int HandleId;

	private IPriceData? CachePriceData;

	private string CurrentPriceColor;

	private bool LeftTimeTextShowState;

	private bool LeftTimeTextShowOnceBuy;

	public bool RefreshRedDotState;

	private EPayShopTipsButtonType TipsButtonType;

	public PayShopItemBase(UUIItem uiItem)
	{
		SourceItem = uiItem;
		Data = null;
		SetNameState = false;
		HandleId = -1;
		CachePriceData = null;
		CurrentPriceColor = "";
		LeftTimeTextShowOnceBuy = false;
		LeftTimeTextShowState = true;
		RefreshRedDotState = true;
	}

	public void Init()
	{
		SetRootActor(((UActorComponent)SourceItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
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
		num2++;
		span[num2] = (15, typeof(UUISpriteTransition));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (3, new Action(TipsClick));
		BtnBindInfo = list2;
	}

	private void TipsClick()
	{
		switch (TipsButtonType)
		{
		case EPayShopTipsButtonType.MonthCard:
			HelpController.Instance.OpenHelpById(9);
			break;
		case EPayShopTipsButtonType.Preview:
			OnClickPreview();
			break;
		}
	}

	private void OnClickPreview()
	{
		int itemId = Data.ItemId;
		if (IsResonantChainOptionalItem(itemId))
		{
			SkipTaskManager.Run(ESkipName.SkipToItemRewardSelectPreview, itemId);
		}
		else
		{
			PayShopUtil.OpenItemPreview(InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId), itemId);
		}
	}

	public void SetDownPriceShowState(bool state)
	{
		((UUIItem)GetSprite(1)).SetUIActive(state);
		GetItem(6).SetUIActive(state);
		((UUIItem)GetText(10)).SetUIActive(state);
	}

	public void SetDownPriceOnlyShow(bool state)
	{
		((UUIItem)GetSprite(1)).SetUIActive(state);
		GetItem(6).SetUIActive(state);
		((UUIItem)GetText(10)).SetUIActive(!state);
	}

	public void OnTimerRefresh(PayShopItemBaseSt data, bool isSelected, int gridIndex)
	{
		if (Data == null || Data.Id != data.Id)
		{
			SetNameState = false;
		}
		Data = data;
		RefreshTimeConnectInfo();
	}

	public void Refresh(PayShopItemBaseSt data, bool isSelected, int gridIndex)
	{
		if (Data == null || Data.Id != data.Id)
		{
			SetNameState = false;
		}
		Data = data;
		LeftTimeTextShowState = true;
		RefreshQualityTexture();
		RefreshTexture();
		RefreshShopItemName();
		RefreshPriceIcon();
		RefreshTipsButton();
		RefreshNormalItemBg();
		RefreshTimeConnectInfo();
	}

	private void RefreshTimeConnectInfo()
	{
		OriginalPriceText();
		RefreshPrice();
		RefreshLeftTimeText();
		RefreshDownTextTipsColor();
		RefreshRedDot();
	}

	protected override void OnBeforeDestroy()
	{
		CancelLoad();
	}

	private void RefreshDownTextTipsColor()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		if (Data.GetTextTipsColor != null)
		{
			string text = Data.GetTextTipsColor();
			((UUIItem)GetText(10)).SetColor(FColor.FromHex(text));
		}
	}

	private void RefreshTipsButton()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		TipsButtonType = CalcTipsButtonType();
		UUIItem val = ((ULGUIBehaviour)GetButton(3)).RootUIComp.Get();
		if (TipsButtonType == EPayShopTipsButtonType.None)
		{
			val.SetUIActive(false);
			return;
		}
		val.SetUIActive(true);
		string resourceId = ((TipsButtonType == EPayShopTipsButtonType.MonthCard) ? "SP_ComIconiTips" : "SP_CommonBtnIcon43");
		string resourcePath = UiResourceConfig.Instance.GetResourcePath(resourceId);
		UniTaskExtensions.Forget(SetSpriteTransitionByPath(resourcePath, GetUiSpriteTransition(15), (EUISelectableSelectionState)5));
	}

	private EPayShopTipsButtonType CalcTipsButtonType()
	{
		if (Data.Id == PayShopConfig.Instance.GetMonthCardShopId())
		{
			return EPayShopTipsButtonType.MonthCard;
		}
		if (CanPreviewItem(Data.ItemId))
		{
			return EPayShopTipsButtonType.Preview;
		}
		return EPayShopTipsButtonType.None;
	}

	private bool CanPreviewItem(int itemId)
	{
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(itemId);
		if (PayShopDefine.PayShopNeedCheckBtnItemTypeSet.Contains(itemDataTypeByConfigId))
		{
			return true;
		}
		return IsResonantChainOptionalItem(itemId);
	}

	private bool IsResonantChainOptionalItem(int itemId)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData == null || !itemConfigData.Parameters.TryGetValue(2, out var value))
		{
			return false;
		}
		GiftPackageConfig instance = GiftPackageConfig.Instance;
		if (instance == null)
		{
			return false;
		}
		Nullable giftPackageConfig = instance.GetGiftPackageConfig(value);
		Nullable val;
		if (!giftPackageConfig.HasValue)
		{
			val = null;
		}
		else
		{
			GiftPackage valueOrDefault = giftPackageConfig.GetValueOrDefault();
			val = valueOrDefault.Type;
		}
		return val == (Nullable)6;
	}

	private void RefreshQualityTexture()
	{
		string payShopItemQualitySpriteByItemIdAndQuality = PayShopModel.Instance.GetPayShopItemQualitySpriteByItemIdAndQuality(Data.ItemId, Data.Quality);
		SetSpriteByPath(payShopItemQualitySpriteByItemIdAndQuality, GetSprite(0), setSize: false);
	}

	private void RefreshTexture()
	{
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(2);
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(Data.ItemId);
		if (Data.IfRechargeItem)
		{
			((UUIItem)texture).SetUIActive(false);
			texture = GetTexture(12);
			((UUIItem)texture).SetUIActive(true);
			string stageImage = Data.StageImage;
			SetTextureByPath(stageImage, texture);
			return;
		}
		if (Data.ShowStageImage != "")
		{
			string showStageImage = Data.ShowStageImage;
			SetTextureByPath(showStageImage, texture);
			return;
		}
		if (itemDataTypeByConfigId == InventoryDefine.EItemDataType.RoleItem)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(Data.ItemId);
			RoleInfo value = roleConfig.Value;
			SetRoleIcon(value.Card, texture, Data.ItemId);
		}
		else
		{
			SetItemIcon(texture, Data.ItemId);
		}
		CancelLoad();
		StartLoad();
	}

	private void CancelLoad()
	{
		if (HandleId != -1)
		{
			ResourceSystem.Instance.CancelAsyncLoad(HandleId);
			HandleId = -1;
		}
	}

	private void StartLoad()
	{
		InventoryDefine.EItemDataType itemDataTypeByConfigId = InventoryConfig.Instance.GetItemDataTypeByConfigId(Data.ItemId);
		UUITexture giftIcon = GetTexture(2);
		if (itemDataTypeByConfigId == InventoryDefine.EItemDataType.PhantomItem)
		{
			string text = UiResourceConfig.Instance?.GetResourcePath("MI_HeadYuan");
			HandleId = ResourceSystem.Instance.LoadAsync<UMaterialInterface>(text, (Action<UMaterialInterface, string>)((UMaterialInterface? materialInterface, string _) =>
			{
				((UUIBatchGeometryRenderable)giftIcon).SetCustomUIMaterial(materialInterface);
			}), 102, "js_undefined");
		}
		else
		{
			((UUIBatchGeometryRenderable)giftIcon).SetCustomUIMaterial((UMaterialInterface)null);
		}
	}

	private void RefreshShopItemName()
	{
		if (!SetNameState)
		{
			GetText(5).SetText(Data.ItemName, true);
			SetNameState = true;
		}
	}

	private void RefreshPriceIcon()
	{
		UUITexture texture = GetTexture(7);
		if (Data.IsDirect)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		IPriceData priceData = Data.PriceData;
		if (priceData.NowPrice == 0)
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		SetItemIcon(texture, priceData.CurrencyId);
	}

	private void OriginalPriceText()
	{
		UUIText text = GetText(9);
		if (Data.IsDirect)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		IPriceData priceData = Data.PriceData;
		if (!priceData.OriginalPrice.HasValue || !priceData.InDiscountTime)
		{
			((UUIItem)text).SetUIActive(false);
			return;
		}
		((UUIItem)text).SetUIActive(true);
		text.SetText("<s>" + priceData.OriginalPrice + "</s>", true);
	}

	private void RefreshPrice()
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		string text = "F9FFFFFF";
		if (!Data.IsDirect && Data.PriceData.OwnNumber() < Data.PriceData.NowPrice)
		{
			text = "F55E66FF";
		}
		if (CachePriceData != null && CachePriceData == Data.PriceData && CurrentPriceColor == text)
		{
			return;
		}
		CurrentPriceColor = text;
		CachePriceData = Data?.PriceData;
		UUIText text2 = GetText(8);
		if (Data.IsDirect)
		{
			string text3 = Data.GetDirectPriceTextFunc?.Invoke();
			if (text3 != null)
			{
				string text4 = text3;
				text2.SetText(text4, true);
				((UUIItem)text2).SetColor(FColor.FromHex(text));
			}
		}
		else
		{
			IPriceData priceData = Data.PriceData;
			if (priceData.NowPrice == 0)
			{
				text2.ShowTextNew("ShopDiscountLabel_4");
			}
			else
			{
				text2.SetText(priceData.NowPrice.ToString(), true);
			}
			string text5 = text;
			((UUIItem)text2).SetColor(FColor.FromHex(text5));
		}
	}

	private void RefreshLeftTimeText()
	{
		string text = Data.GetShopTipsText?.Invoke();
		UUIText text2 = GetText(4);
		if (LeftTimeTextShowOnceBuy && Data.OnceBuyLimitCount > 0)
		{
			((UUIItem)text2).SetUIActive(true);
			LguiUtil.Instance.SetLocalTextNew(text2, "SingleBuyLimit", new _003C_003Ez__ReadOnlySingleElementList<object>(Data.OnceBuyLimitCount));
		}
		else if (LeftTimeTextShowState && !StringUtils.IsEmpty(text))
		{
			((UUIItem)text2).SetUIActive(true);
			text2.SetText(text, true);
		}
		else
		{
			((UUIItem)text2).SetUIActive(false);
		}
	}

	public void SetLeftTimeTextShowOnceBuy(bool state)
	{
		LeftTimeTextShowOnceBuy = state;
		if (Data != null)
		{
			int onceBuyLimitCount = Data.OnceBuyLimitCount;
			UUIText text = GetText(4);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(LeftTimeTextShowOnceBuy && onceBuyLimitCount > 0);
			}
			LguiUtil.Instance.SetLocalTextNew(text, "SingleBuyLimit", new _003C_003Ez__ReadOnlySingleElementList<object>(onceBuyLimitCount));
		}
	}

	public void SetLeftTimeTextShowState(bool state)
	{
		LeftTimeTextShowState = state;
		if (Data != null && !LeftTimeTextShowOnceBuy)
		{
			string text = Data.GetShopTipsText?.Invoke();
			UUIText? text2 = GetText(4);
			if (text2 != null)
			{
				((UUIItem)text2).SetUIActive(LeftTimeTextShowState && !StringUtils.IsEmpty(text));
			}
		}
	}

	public void SetNameTextShowState(bool state)
	{
		((UUIItem)GetText(5)).SetUIActive(state);
	}

	public void SetRedDotVisible(bool state)
	{
		GetItem(11).SetUIActive(state);
	}

	public void RefreshRedDot()
	{
		if (RefreshRedDotState && Data.RedDotExistFunc != null)
		{
			SetRedDotVisible(Data.RedDotExistFunc());
		}
	}

	private void RefreshNormalItemBg()
	{
		UUIItem? item = GetItem(13);
		if (item != null)
		{
			item.SetUIActive(!Data.IfRechargeItem);
		}
	}
}
