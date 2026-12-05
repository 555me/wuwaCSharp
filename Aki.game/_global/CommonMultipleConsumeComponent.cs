using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.Consume;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CommonMultipleConsumeComponent : UiPanelBase
{
	private class ECommonMultipleConsumeComponent
	{
		public const int ConsumeTexture = 0;

		public const int ConsumeText = 1;

		public const int OwnTexture = 2;

		public const int OwnText = 3;

		public const int LoopScrollView = 4;

		public const int AutoButton = 5;

		public const int AddMaterialText = 6;

		public const int StrengthItem = 7;

		public const int MaterialItem = 8;

		public const int ConditionButton = 9;

		public const int ConditionText = 10;

		public const int ConditionViewItem = 11;

		public const int CostRootItem = 12;

		public const int MaterialRootItem = 13;

		public const int TitleLayoutItem = 14;
	}

	protected ButtonItem? StrengthItem;

	protected LoopScrollView<ConsumeItem, TCommonMultipleConsumeData>? LoopScrollView;

	protected List<TCommonMultipleConsumeData> ConsumeList;

	protected CommonConditionFilterComponent? CommonConditionFilterComponent;

	protected int MaxCount;

	protected bool EnoughMoney;

	protected int QualityId;

	private bool IsNeedShowMaterial;

	private string ButtonText;

	private TCommonConditionFilterFunction? ConditionFilterFunction;

	protected CommonMultipleConsumeFunction ConsumeFunction;

	public bool NeedConditionFilter;

	public EUiViewName? BelongView;

	public CommonMultipleConsumeComponent(UUIItem uiItem, CommonMultipleConsumeFunction consumeFunction, bool needConditionFilter = true, EUiViewName? belongView = null)
	{
		ConsumeFunction = consumeFunction;
		NeedConditionFilter = needConditionFilter;
		BelongView = belongView;
		ConsumeList = new List<TCommonMultipleConsumeData>();
		MaxCount = 0;
		EnoughMoney = true;
		QualityId = 0;
		IsNeedShowMaterial = true;
		ButtonText = "WeaponLevelUpText";
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 15;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUILoopScrollViewComponent));
		num2++;
		span[num2] = (5, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (6, typeof(UUIText));
		num2++;
		span[num2] = (7, typeof(UUIItem));
		num2++;
		span[num2] = (8, typeof(UUIItem));
		num2++;
		span[num2] = (9, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (10, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (14, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 2;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (5, new Action(AutoClick));
		num++;
		span2[num] = (9, new Action(ConditionClick));
		BtnBindInfo = list2;
	}

	private void AutoClick()
	{
		if (ConsumeFunction.AutoFunction != null)
		{
			ConsumeFunction.AutoFunction(QualityId);
		}
	}

	private void ConditionClick()
	{
		CommonConditionFilterComponent.UpdateComponent(QualityId);
	}

	protected override void OnStart()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		StrengthItem = new ButtonItem(GetItem(7));
		StrengthItem.SetFunction((int data) =>
		{
			ConsumeFunction.StrengthFunction?.Invoke(data);
		});
		UUILoopScrollViewComponent loopScrollViewComponent = GetLoopScrollViewComponent(4);
		AActor owner = ((UActorComponent)GetItem(8)).GetOwner();
		AUIBaseActor gridActor = (AUIBaseActor)(object)((owner is AUIBaseActor) ? owner : null);
		LoopScrollView = new LoopScrollView<ConsumeItem, TCommonMultipleConsumeData>(loopScrollViewComponent, gridActor, InitItem);
		((ULGUIBehaviour)GetButton(9)).RootUIComp.Get().SetUIActive(NeedConditionFilter);
		if (NeedConditionFilter)
		{
			CommonConditionFilterComponent = new CommonConditionFilterComponent(GetItem(11), ConditionFunction);
			CommonConditionFilterComponent.RefreshQualityList(CommonConfig.Instance.GetItemQualityList());
			CommonConditionFilterComponent.SetActive(visibility: false);
		}
		MaxCount = WeaponConfig.Instance.GetMaterialItemMaxCount();
	}

	private void ConditionFunction(int qualityId, string text)
	{
		QualityId = qualityId;
		GetText(10).ShowTextNew(text);
		if (ConditionFilterFunction != null)
		{
			ConditionFilterFunction(qualityId);
		}
	}

	public void RefreshConditionFilter(int qualityId, string text)
	{
		QualityId = qualityId;
		GetText(10).ShowTextNew(text);
	}

	private ConsumeItem InitItem()
	{
		ConsumeItem consumeItem = new ConsumeItem(null, BelongView);
		consumeItem.SetButtonFunction((int? incId, int? itemId) =>
		{
			ConsumeFunction.MaterialItemFunction?.Invoke(incId, itemId);
		});
		return consumeItem;
	}

	private TCommonMultipleConsumeData UpdateItem(int gridIndex)
	{
		return ConsumeList[gridIndex];
	}

	protected override void OnBeforeDestroy()
	{
		if (StrengthItem != null)
		{
			StrengthItem.Destroy();
			StrengthItem = null;
		}
		if (CommonConditionFilterComponent != null)
		{
			CommonConditionFilterComponent.Destroy();
			CommonConditionFilterComponent = null;
		}
	}

	public void UpdateComponent(int moneyId, int costCount, List<TCommonMultipleConsumeData> consumeList)
	{
		SetMaxState(inMax: false);
		ConsumeList = consumeList;
		LoopScrollView.ReloadProxyData(UpdateItem, MaxCount);
		LguiUtil.Instance.SetLocalText(GetText(6), "WeaponMaterialLengthText", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { consumeList.Count, MaxCount }));
		UUIText text = GetText(1);
		UUIText text2 = GetText(3);
		int playerMoney = PlayerInfoModel.Instance.GetPlayerMoney(moneyId);
		EnoughMoney = UiComponentUtil.SetMoneyState(text, text2, costCount, playerMoney);
	}

	public void SetMaxState(bool inMax)
	{
		GetItem(12).SetUIActive(!inMax);
		if (IsNeedShowMaterial)
		{
			GetItem(13).SetUIActive(!inMax);
		}
		SetStrengthItemEnable(!inMax);
		if (inMax)
		{
			SetStrengthItemText("LevelUpMax");
		}
		else
		{
			SetStrengthItemText(ButtonText);
		}
	}

	public void SetStrengthItemText(string text)
	{
		StrengthItem.SetLocalText(text);
	}

	public void SetStrengthTextCode(string text)
	{
		ButtonText = text;
	}

	public void SetStrengthItemEnable(bool state)
	{
		StrengthItem.SetEnableClick(state);
	}

	public int GetConsumeListSize()
	{
		return ConsumeList.Count;
	}

	public bool GetEnoughMoney()
	{
		return EnoughMoney;
	}

	public void SetIsNeedShowMaterial(bool isNeed)
	{
		IsNeedShowMaterial = isNeed;
	}

	public void ShowMaterialItem(bool show)
	{
		GetItem(13).SetUIActive(show);
	}

	public void ShowConditionViewItem(bool show)
	{
		GetItem(11).SetUIActive(show);
	}

	public void SetIsNeedShowTitleLayout(bool isNeed)
	{
		GetItem(14).SetUIActive(isNeed);
	}

	public void SetMaxCount(int count)
	{
		MaxCount = count;
	}

	public void SetConsumeTexture(int itemId)
	{
		SetItemIcon(GetTexture(0), itemId);
		SetItemIcon(GetTexture(2), itemId);
	}

	public LoopScrollView<ConsumeItem, TCommonMultipleConsumeData>? GetSelfLoopScroll()
	{
		return LoopScrollView;
	}

	public void SetConditionFilterFunction(TCommonConditionFilterFunction filterFunc)
	{
		ConditionFilterFunction = filterFunc;
	}
}
