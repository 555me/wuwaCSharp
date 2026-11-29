using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Protocol;
using CSharpScript.Game.Module.FloroRanch;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class FloroRanchCommonTipItem : UiPanelBase
{
	private class EComponentDefine
	{
		public const int TipItem = 0;

		public const int Name = 1;

		public const int TypeName = 2;

		public const int IconTexture = 3;

		public const int CardRaceItem = 4;

		public const int CardRaceIcon = 5;

		public const int CardRace = 6;

		public const int SalaryItem = 7;

		public const int BasicSalaryIconTexture = 8;

		public const int Salary = 9;

		public const int TagDesc = 10;

		public const int BuffPanel = 11;

		public const int BuffLayout = 12;

		public const int BuffItem = 13;

		public const int DeleteButton = 14;

		public const int DeleteIconTexture = 15;

		public const int DeleteNumber = 16;

		public const int DeleteButtonText = 17;

		public const int QualityTexture = 18;

		public const int QualityBTexture = 19;

		public const int PhantomIconItem = 20;

		public const int ToyRaceItem = 21;

		public const int ToyRaceIcon = 22;

		public const int ScrollView = 23;

		public const int Toggle = 24;

		public const int ToyLevelText = 25;

		public const int NoSellItem = 26;
	}

	private GenericLayout<FloroRanchBuffItem, FloroRanchBuffData>? BuffLayout;

	private IFloroRanchCommonTipParam ParamData;

	private int Price;

	public ETermExplanationGroup TermGroup;

	private readonly Func<FloroRanchBuffItem> CreateBuffItem = () => new FloroRanchBuffItem();

	protected override void OnRegisterComponent()
	{
		int num = 27;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUITexture));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIVerticalLayout));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (15, typeof(UUITexture));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIText));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUITexture));
		num2++;
		span[num2] = (20, typeof(UUIItem));
		num2++;
		span[num2] = (21, typeof(UUIItem));
		num2++;
		span[num2] = (22, typeof(UUITexture));
		num2++;
		span[num2] = (23, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (24, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (25, typeof(UUIText));
		num2++;
		span[num2] = (26, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (14, new Action(OnDeleteButtonClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		BuffLayout = new GenericLayout<FloroRanchBuffItem, FloroRanchBuffData>((UUILayoutBase)(object)GetVerticalLayout(12), CreateBuffItem);
		UUIExtendToggle? extendToggle = GetExtendToggle(24);
		if (extendToggle != null)
		{
			extendToggle.SetToggleStateForce((EToggleState)2, false, false, false);
		}
		RegisterTermExplanation();
	}

	protected override void OnBeforeDestroy()
	{
		UnRegisterTermExplanation();
	}

	public void RefreshInfoTipByParam(IFloroRanchCommonTipParam param)
	{
		ParamData = param;
		InitTipItem();
		switch (param.TipType)
		{
		case EFloroRanchCommonTipType.Entity:
			RefreshEntityTip();
			break;
		case EFloroRanchCommonTipType.Currency:
			RefreshCurrencyTip();
			break;
		case EFloroRanchCommonTipType.Toy:
			RefreshToyTip(param.ToyData);
			break;
		case EFloroRanchCommonTipType.Card:
			RefreshCardTip(param.CardData, null);
			break;
		}
		UUIScrollViewWithScrollbarComponent? scrollViewWithScrollbar = GetScrollViewWithScrollbar(23);
		if (scrollViewWithScrollbar != null)
		{
			((UUIScrollViewComponent)scrollViewWithScrollbar).SetScrollProgress(0f);
		}
		UUIItem? rootItem = GetRootItem();
		if (rootItem != null)
		{
			rootItem.SetUIActive(true);
		}
	}

	private void InitTipItem()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		UUIText? text = GetText(2);
		if (text != null)
		{
			((UUIItem)text).SetUIActive(false);
		}
		UUIButtonComponent? button = GetButton(14);
		if (button != null)
		{
			UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
			if (val != null)
			{
				val.SetUIActive(false);
			}
		}
		GetItem(26).SetUIActive(false);
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(7);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(4);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(20);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		UUIItem? item5 = GetItem(21);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
		UUIText? text2 = GetText(25);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(false);
		}
	}

	private void RefreshCurrencyTip()
	{
		FloroRanchCurrencyData floroRanchCurrencyData = ParamData?.CurrencyData;
		if (floroRanchCurrencyData == null)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "currencyData为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.ShowTextNew(floroRanchCurrencyData.ConfigData.GetName());
		}
		UUIText? text2 = GetText(10);
		if (text2 != null)
		{
			text2.ShowTextNew(floroRanchCurrencyData.ConfigData.GetDesc());
		}
		SetTextureShowUntilLoaded(floroRanchCurrencyData.ConfigData.GetIcon(), GetTexture(3));
		FloroRanchRarityData qualityData = floroRanchCurrencyData.ConfigData.GetQualityData();
		SetTextureShowUntilLoaded(qualityData.GetRarityDetailCardBigBg(), GetTexture(18));
		SetTextureShowUntilLoaded(qualityData.GetRarityDetailCardSmallBg(), GetTexture(19));
		Price = 0;
	}

	private void RefreshEntityTip()
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		//IL_0166: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchEntityBase floroRanchEntityBase = ParamData?.EntityData;
		if (floroRanchEntityBase == null)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "cardEntity为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		EFloroRanchEntityType entityType = floroRanchEntityBase.EntityType;
		FloroRanchEntityDataComponent floroRanchEntityDataComponent = floroRanchEntityBase.CheckGetComponent<FloroRanchEntityDataComponent>();
		switch (entityType)
		{
		case EFloroRanchEntityType.Card:
		{
			FloroRanchCardDataComponent floroRanchCardDataComponent = floroRanchEntityBase.CheckGetComponent<FloroRanchCardDataComponent>();
			RefreshCardTip(floroRanchCardDataComponent.CardData, floroRanchEntityDataComponent.DailySaleData);
			UUIText? text3 = GetText(17);
			if (text3 != null)
			{
				text3.ShowTextNew("Farm_Edit3".ToString());
			}
			UUIButtonComponent? button2 = GetButton(14);
			if (button2 != null)
			{
				UUIItem val2 = ((ULGUIBehaviour)button2).RootUIComp.Get();
				if (val2 != null)
				{
					val2.SetUIActive(true);
				}
			}
			break;
		}
		case EFloroRanchEntityType.Toy:
		{
			FloroRanchToyDataComponent? floroRanchToyDataComponent = floroRanchEntityBase.CheckGetComponent<FloroRanchToyDataComponent>();
			FloroRanchToyData toyData = floroRanchToyDataComponent.ToyData;
			int level = floroRanchToyDataComponent.Level;
			if (level > 0)
			{
				LguiUtil.Instance.SetLocalTextNew(GetText(25), "Farm_ToyLevelText", new _003C_003Ez__ReadOnlySingleElementList<object>(level));
			}
			UUIText? text = GetText(25);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(level > 0);
			}
			RefreshToyTip(toyData);
			bool flag = toyData.CheckCanSell();
			if (flag)
			{
				UUIText? text2 = GetText(17);
				if (text2 != null)
				{
					text2.ShowTextNew("Farm_Edit2".ToString());
				}
			}
			GetItem(26).SetUIActive(!flag);
			UUIButtonComponent? button = GetButton(14);
			if (button != null)
			{
				UUIItem val = ((ULGUIBehaviour)button).RootUIComp.Get();
				if (val != null)
				{
					val.SetUIActive(flag);
				}
			}
			break;
		}
		}
		RefreshTag(floroRanchEntityDataComponent.TagData);
		RefreshBuffTip(floroRanchEntityBase);
	}

	private void RefreshCardTip(FloroRanchCardData cardData, FloroRanchCurrencyData currencyData)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew("Farm_CardType1");
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		UUIText? text3 = GetText(1);
		if (text3 != null)
		{
			text3.ShowTextNew(cardData.GetName());
		}
		RefreshTag(cardData.TagData);
		SetTextureShowUntilLoaded(cardData.GetIcon(), GetTexture(3));
		UUIText? text4 = GetText(6);
		if (text4 != null)
		{
			text4.ShowTextNew(cardData.GetRaceName());
		}
		FloroRanchCurrencyData floroRanchCurrencyData = currencyData;
		if (floroRanchCurrencyData == null)
		{
			floroRanchCurrencyData = new FloroRanchCurrencyData(ECurrencyType.Salary);
			floroRanchCurrencyData.SetAmount(cardData.GetBasicSalary());
		}
		long amount = floroRanchCurrencyData.GetAmount();
		UUIText? text5 = GetText(9);
		if (text5 != null)
		{
			text5.SetText(FloroRanchModel.Instance.GetCoinText(amount), true);
		}
		SetTextureShowUntilLoaded(floroRanchCurrencyData.ConfigData.GetSmallIcon(), GetTexture(8));
		GetItem(7).SetUIActive(true);
		FloroRanchRaceData floroRanchRaceData = FloroRanchModel.Instance.GetFloroRanchRaceData(cardData.GetRace());
		if (floroRanchRaceData != null)
		{
			SetTextureShowUntilLoaded(floroRanchRaceData.SmallIcon, GetTexture(5));
			UUIItem? item = GetItem(4);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
		FloroRanchRarityData cardQualityData = cardData.GetCardQualityData();
		SetTextureShowUntilLoaded(cardQualityData.GetRarityDetailCardBigBg(), GetTexture(18));
		SetTextureShowUntilLoaded(cardQualityData.GetRarityDetailCardSmallBg(), GetTexture(19));
		FloroRanchCurrencyData diamondData = FloroRanchGamePlayModel.Instance.DiamondData;
		int num = (Price = cardData.GetDeleteCost());
		UUIText text6 = GetText(16);
		text6.SetText($"-{num}", true);
		if (diamondData.GetAmount() < num)
		{
			((UUIItem)text6).useChangeColor = true;
		}
		else
		{
			((UUIItem)text6).useChangeColor = false;
		}
		SetTextureShowUntilLoaded(diamondData.ConfigData.GetSmallIcon(), GetTexture(15));
		UUIItem? item2 = GetItem(20);
		if (item2 != null)
		{
			item2.SetUIActive(cardData.IsSpecialPhantom);
		}
	}

	private void RefreshToyTip(FloroRanchToyData toyData)
	{
		UUIText? text = GetText(2);
		if (text != null)
		{
			text.ShowTextNew("Farm_CardType2");
		}
		UUIText? text2 = GetText(2);
		if (text2 != null)
		{
			((UUIItem)text2).SetUIActive(true);
		}
		UUIText? text3 = GetText(1);
		if (text3 != null)
		{
			text3.ShowTextNew(toyData.GetName());
		}
		RefreshTag(toyData.TagData);
		SetTextureShowUntilLoaded(toyData.GetIcon(), GetTexture(3));
		FloroRanchRarityData toyQualityData = toyData.GetToyQualityData();
		SetTextureShowUntilLoaded(toyQualityData.GetRarityDetailCardBigBg(), GetTexture(18));
		SetTextureShowUntilLoaded(toyQualityData.GetRarityDetailCardSmallBg(), GetTexture(19));
		int deleteEarn = toyData.GetDeleteEarn();
		UUIText? text4 = GetText(16);
		text4.SetText($"+{deleteEarn}", true);
		((UUIItem)text4).useChangeColor = false;
		FloroRanchCurrencyConfigData floroRanchCurrencyConfig = FloroRanchModel.Instance.GetFloroRanchCurrencyConfig(ECurrencyType.Diamond);
		SetTextureShowUntilLoaded(floroRanchCurrencyConfig.GetSmallIcon(), GetTexture(15));
		FloroRanchRaceData toyRaceData = toyData.GetToyRaceData();
		if (toyRaceData != null)
		{
			UUIItem? item = GetItem(21);
			if (item != null)
			{
				item.SetUIActive(true);
			}
			SetTextureShowUntilLoaded(toyRaceData.SmallIcon, GetTexture(22));
		}
		Price = 0;
	}

	private void RefreshTag(FloroRanchTagData tagData)
	{
		if (tagData.TagId <= 0)
		{
			UUIText? text = GetText(10);
			if (text != null)
			{
				((UUIItem)text).SetUIActive(false);
			}
			return;
		}
		UUIText? text2 = GetText(10);
		if (text2 != null)
		{
			text2.SetText(tagData.Desc, true);
		}
		UUIText? text3 = GetText(10);
		if (text3 != null)
		{
			((UUIItem)text3).SetUIActive(true);
		}
	}

	private void RefreshBuffTip(FloroRanchEntityBase entityData)
	{
		FloroRanchEntityDataComponent floroRanchEntityDataComponent = entityData.CheckGetComponent<FloroRanchEntityDataComponent>();
		if (floroRanchEntityDataComponent == null)
		{
			return;
		}
		List<FloroRanchBuffData> tipShowBuffList = floroRanchEntityDataComponent.TipShowBuffList;
		if (tipShowBuffList == null || tipShowBuffList.Count > 0)
		{
			BuffLayout?.RefreshByData(tipShowBuffList);
			UUIItem? item = GetItem(11);
			if (item != null)
			{
				item.SetUIActive(true);
			}
		}
	}

	private void RegisterTermExplanation()
	{
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(10),
			ViewType = ETermExplanationViewType.Center,
			Style = ETermExplanationViewStyle.FloroRanch,
			ReportType = ETermExplanationReportType.FloroRanch,
			Group = TermGroup
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	private void UnRegisterTermExplanation()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(10));
	}

	private void OnDeleteButtonClick()
	{
		if (ParamData == null || ParamData.TipType != EFloroRanchCommonTipType.Entity)
		{
			return;
		}
		FloroRanchEntityBase entityData = ParamData.EntityData;
		if (entityData == null)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "删除按钮点击 entityData为空", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (entityData.EntityType == EFloroRanchEntityType.Toy)
		{
			FloroRanchToyDataComponent floroRanchToyDataComponent = entityData.CheckGetComponent<FloroRanchToyDataComponent>();
			if (floroRanchToyDataComponent == null)
			{
				return;
			}
			FloroRanchToyData? toyData = floroRanchToyDataComponent.ToyData;
			if (toyData == null || !toyData.CheckCanSell())
			{
				return;
			}
		}
		if (FloroRanchGamePlayModel.Instance.DiamondData.GetAmount() < Price)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("Farm_MoneyNotEnough".ToString());
			return;
		}
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		int entityId = entityData.EntityId;
		FloroRanchActivityData currentActivityData = FloroRanchGamePlayModel.Instance.GetCurrentActivityData();
		if (currentActivityData == null)
		{
			Log.Instance.Error((ELogModule)249, (ELogAuthor)79, "删除按钮点击 当前不在弗洛洛玩法内，无法执行删除", default(ReadOnlySpan<(string, object)>));
			return;
		}
		FloroRanchController.Instance.SendFloroRanchPlayRemoveUnitRequest(currentActivityData.Id, subInstanceId, entityId, (FloroRanchPlayRemoveUnitResponse? _) =>
		{
			ParamData.RemoveCallback?.Invoke(entityData);
		});
	}
}
