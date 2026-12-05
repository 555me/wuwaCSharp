using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.FloroRanch;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FloroRanchCardItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int ToggleRoot = 0;

		public const int TextureQualityA = 1;

		public const int TextureQualityB = 2;

		public const int TextName = 3;

		public const int TextureIconBg = 4;

		public const int TextureIcon = 5;

		public const int TextTypeName = 6;

		public const int ItemRacePanel = 7;

		public const int TextureRaceIcon = 8;

		public const int TextRaceName = 9;

		public const int ItemIncomePanel = 10;

		public const int TextureIncomeIcon = 11;

		public const int TextIncomeNum = 12;

		public const int TextDescription = 13;

		public const int ItemPhantomIcon = 14;

		public const int ItemNew = 15;

		public const int TextureSelect = 16;

		public const int ItemUnknownPanel = 17;

		public const int TextureIconMask = 18;

		public const int CardItemRoot = 19;

		public const int GoldCardQualityTexture = 20;

		public const int GoldCardQualityTextureB = 21;

		public const int ItemToyRaceType = 22;

		public const int TextureToyRaceIcon = 23;

		public const int RecommendSprite = 24;
	}

	private int CardId;

	private EFloroRanchActivityDataType? ActivityDataType;

	public EFloroRanchCardType CardType;

	public IFloroRanchCardOrToyData CardData;

	public string UnlockConditionText = "";

	public ETermExplanationViewType OverrideTermViewType;

	protected Action<int, int>? OnToggleCallBack;

	private Func<int, bool>? OnCanExecuteChangeCallBack;

	private LevelSequencePlayer LevelSequencePlayer;

	protected override void OnRegisterComponent()
	{
		int num = 25;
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
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUITexture));
		num2++;
		span[num2] = (5, typeof(UUITexture));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUITexture));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (10, typeof(UUIItem));
		num2++;
		span[num2] = (11, typeof(UUITexture));
		num2++;
		span[num2] = (12, typeof(UUIText));
		num2++;
		span[num2] = (13, typeof(UUIText));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIItem));
		num2++;
		span[num2] = (16, typeof(UUITexture));
		num2++;
		span[num2] = (17, typeof(UUIItem));
		num2++;
		span[num2] = (18, typeof(UUITexture));
		num2++;
		span[num2] = (19, typeof(UUIItem));
		num2++;
		span[num2] = (20, typeof(UUITexture));
		num2++;
		span[num2] = (21, typeof(UUITexture));
		num2++;
		span[num2] = (22, typeof(UUIItem));
		num2++;
		span[num2] = (23, typeof(UUITexture));
		num2++;
		span[num2] = (24, typeof(UUISprite));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
		RegisterTermView();
		LevelSequencePlayer = new LevelSequencePlayer(GetRootItem());
	}

	protected override void OnBeforeDestroy()
	{
		UnRegisterTermView();
	}

	public void SetActivityDataType(EFloroRanchActivityDataType activityDataType)
	{
		ActivityDataType = activityDataType;
	}

	private FloroRanchActivityData GetActivityDataForUnlock()
	{
		return FloroRanchModel.Instance.GetActivityData(ActivityDataType.GetValueOrDefault());
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		GetItem(19).SetAlpha(0f);
		CardId = data;
		if (CardType == EFloroRanchCardType.Phantom)
		{
			RefreshPhantomCardData();
		}
		else
		{
			RefreshToyCardData();
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), CardData.GetName());
		GetText(13).SetText(CardData.Desc, true);
		GetText(13).bBestFit = false;
		FloroRanchRarityData floroRanchRarity = FloroRanchModel.Instance.GetFloroRanchRarity(CardData.GetRarity());
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(true);
		}
		SetTextureShowUntilLoaded(CardData.GetIcon(), GetTexture(5));
		SetTextureShowUntilLoaded(CardData.GetIcon(), GetTexture(18));
		SetTextureShowUntilLoaded(floroRanchRarity.GetRarityDetailCardBigBg(), GetTexture(1));
		SetTextureShowUntilLoaded(floroRanchRarity.GetRarityDetailCardSmallBg(), GetTexture(2));
		SetTextureShowUntilLoaded(floroRanchRarity.GetSelectTexture(), GetTexture(16));
		bool flag = floroRanchRarity.IsGoldRarity();
		UUITexture? texture2 = GetTexture(20);
		if (texture2 != null)
		{
			((UUIItem)texture2).SetUIActive(false);
		}
		UUITexture? texture3 = GetTexture(21);
		if (texture3 != null)
		{
			((UUIItem)texture3).SetUIActive(flag || floroRanchRarity.IsSpecialRarity());
		}
		UUITexture? texture4 = GetTexture(1);
		if (texture4 != null)
		{
			((UUIBatchGeometryRenderable)texture4).SetIsGray(false);
		}
		UUITexture? texture5 = GetTexture(2);
		if (texture5 != null)
		{
			((UUIBatchGeometryRenderable)texture5).SetIsGray(false);
		}
		FloroRanchCurrencyConfigData floroRanchCurrencyConfig = FloroRanchModel.Instance.GetFloroRanchCurrencyConfig(ECurrencyType.Salary);
		SetTextureShowUntilLoaded(floroRanchCurrencyConfig.GetIcon(), GetTexture(11));
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		FloroRanchActivityData activityDataForUnlock = GetActivityDataForUnlock();
		UnlockConditionText = ((CardType == EFloroRanchCardType.Phantom) ? activityDataForUnlock.GetCardConditionText(CardId) : activityDataForUnlock.GetToyConditionText(CardId));
		RefreshRecommendSprite();
	}

	public void RefreshPhantomCardData()
	{
		FloroRanchActivityData activityDataForUnlock = GetActivityDataForUnlock();
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(true);
		}
		FloroRanchCardData floroRanchCardData = (FloroRanchCardData)(CardData = FloroRanchModel.Instance.GetFloroRanchCardData(CardId));
		UUIText? text = GetText(12);
		if (text != null)
		{
			text.SetText(floroRanchCardData.GetBasicSalary().ToString(), true);
		}
		FloroRanchRaceData floroRanchRaceData = FloroRanchModel.Instance.GetFloroRanchRaceData(floroRanchCardData.GetRace());
		LguiUtil.Instance.SetLocalTextNew(GetText(9), floroRanchRaceData.GetRaceName());
		SetTextureShowUntilLoaded(floroRanchRaceData.SmallIcon, GetTexture(8));
		UUIItem? item3 = GetItem(14);
		if (item3 != null)
		{
			item3.SetUIActive(floroRanchCardData.IsSpecialPhantom);
		}
		UUIItem? item4 = GetItem(15);
		if (item4 != null)
		{
			item4.SetUIActive(activityDataForUnlock.IsCardHasNewLabel(CardId));
		}
		UUIText? text2 = GetText(6);
		if (text2 != null)
		{
			text2.ShowTextNew("Farm_CardType1");
		}
		UUIItem? item5 = GetItem(22);
		if (item5 != null)
		{
			item5.SetUIActive(false);
		}
	}

	public void RefreshToyCardData()
	{
		FloroRanchToyData floroRanchToyData = (FloroRanchToyData)(CardData = FloroRanchModel.Instance.GetFloroRanchToyData(CardId));
		UUIItem? item = GetItem(7);
		if (item != null)
		{
			item.SetUIActive(false);
		}
		UUIItem? item2 = GetItem(10);
		if (item2 != null)
		{
			item2.SetUIActive(false);
		}
		UUIItem? item3 = GetItem(14);
		if (item3 != null)
		{
			item3.SetUIActive(false);
		}
		UUIItem? item4 = GetItem(15);
		if (item4 != null)
		{
			item4.SetUIActive(false);
		}
		UUIText? text = GetText(6);
		if (text != null)
		{
			text.ShowTextNew("Farm_CardType2");
		}
		UUIItem? item5 = GetItem(22);
		if (item5 != null)
		{
			item5.SetUIActive(true);
		}
		FloroRanchRaceData toyRaceData = floroRanchToyData.GetToyRaceData();
		if (toyRaceData != null)
		{
			UUIItem? item6 = GetItem(22);
			if (item6 != null)
			{
				item6.SetUIActive(true);
			}
			SetTextureShowUntilLoaded(toyRaceData.SmallIcon, GetTexture(23));
		}
		else
		{
			UUIItem? item7 = GetItem(22);
			if (item7 != null)
			{
				item7.SetUIActive(false);
			}
		}
	}

	public void HideNewLabel()
	{
		UUIItem? item = GetItem(15);
		if (item != null)
		{
			item.SetUIActive(false);
		}
	}

	public void SetLock()
	{
		UUIText? text = GetText(3);
		if (text != null)
		{
			text.SetText("??", true);
		}
		UUIText? text2 = GetText(12);
		if (text2 != null)
		{
			text2.SetText("+?", true);
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(13), UnlockConditionText);
		GetText(13).bBestFit = false;
		UUIItem? item = GetItem(17);
		if (item != null)
		{
			item.SetUIActive(true);
		}
		UUITexture? texture = GetTexture(5);
		if (texture != null)
		{
			((UUIItem)texture).SetUIActive(false);
		}
		RefreshRecommendSprite();
	}

	private void RefreshRecommendSprite()
	{
		FloroRanchActivityData activityDataForUnlock = GetActivityDataForUnlock();
		int subInstanceId = FloroRanchGamePlayModel.Instance.SubInstanceId;
		bool flag = activityDataForUnlock.IsSubDungeonRecommendItem(subInstanceId, CardId, CardType);
		UUISprite sprite = GetSprite(24);
		if (!flag)
		{
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
		}
		else if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(true);
		}
	}

	public void SetInteractive(bool interactiveEnable)
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			((UUISelectableComponent)extendToggle).SetSelfInteractive(interactiveEnable);
		}
	}

	private void OnClickToggle(EToggleState toggleState)
	{
		if (OnToggleCallBack != null)
		{
			OnToggleCallBack(GridIndex, CardId);
		}
	}

	public void SetToggleCallBack(Action<int, int> callBack)
	{
		OnToggleCallBack = callBack;
	}

	public void SetCanToggleExecuteFunction(Func<int, bool> canExecuteFunction)
	{
		OnCanExecuteChangeCallBack = canExecuteFunction;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(isSelect: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isSelect: false);
	}

	public void SetToggleState(bool isSelect)
	{
		GetExtendToggle(0).SetToggleStateForce((EToggleState)(isSelect ? 1 : 0), false, false, false);
	}

	private void RegisterTermView()
	{
		ETermExplanationViewType eTermExplanationViewType = ((OverrideTermViewType != ETermExplanationViewType.Center) ? OverrideTermViewType : ETermExplanationViewType.Center);
		TermExplanationRegistryParam param = new TermExplanationRegistryParam
		{
			UiText = GetText(13),
			ViewType = eTermExplanationViewType,
			ReportType = ETermExplanationReportType.FloroRanch,
			AttachDirection = ((eTermExplanationViewType == ETermExplanationViewType.Side) ? new ETermExplanationViewAttachDirection?(ETermExplanationViewAttachDirection.Left) : ((ETermExplanationViewAttachDirection?)null)),
			AttachItem = GetRootItem(),
			Group = ETermExplanationGroup.FloroRanchCard,
			Style = ETermExplanationViewStyle.FloroRanch
		};
		TermExplanationController.Instance.RegisterTextHyperlinkByParam(param);
	}

	private void UnRegisterTermView()
	{
		TermExplanationController.Instance.UnRegisterTextHyperlink(GetText(13));
	}

	private bool OnCanExecuteChange()
	{
		if (OnCanExecuteChangeCallBack != null)
		{
			return OnCanExecuteChangeCallBack(GridIndex);
		}
		return true;
	}

	public void PlayAppearAnim()
	{
		FloroRanchRarityData floroRanchRarity = FloroRanchModel.Instance.GetFloroRanchRarity(CardData.GetRarity());
		if (floroRanchRarity.IsGoldRarity() || floroRanchRarity.IsSpecialRarity())
		{
			LevelSequencePlayer.PlayLevelSequenceByName("GoldCard");
		}
		else
		{
			LevelSequencePlayer.PlayLevelSequenceByName("Start");
		}
	}

	public void StopAppearAnim()
	{
		LevelSequencePlayer.StopCurrentSequence();
		GetItem(19).SetAlpha(0f);
	}

	public void SetItemAlpha(float alpha)
	{
		GetItem(19).SetAlpha(alpha);
	}
}
