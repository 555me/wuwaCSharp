using System;
using System.Collections.Generic;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common.NumberSelect;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using Cysharp.Threading.Tasks;
using UnrealEngine;

public class AcquireView : UiViewBase
{
	public enum EAcquireViewDefine
	{
		GenericScrollView,
		LoopScrollItem,
		TitleText,
		LeftButton,
		RightButton,
		ItemNameText,
		LeftButtonText,
		RightButtonText,
		MidButton,
		OpenNextButton,
		NumberSelect
	}

	private UUIText? ItemNameText;

	private GenericScrollView<CommonItemSmallItemGrid>? GenericScrollView;

	private UUIText? LeftButtonText;

	private UUIText? RightButtonText;

	private UUIText? TitleText;

	private AcquireData? AcquireData;

	private NumberSelectComponent? NumberSelect;

	public AcquireView(UiViewInfo viewInfo)
		: base(viewInfo)
	{
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIScrollViewWithScrollbarComponent)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIText)),
			(3, typeof(UUIButtonComponent)),
			(4, typeof(UUIButtonComponent)),
			(5, typeof(UUIText)),
			(6, typeof(UUIText)),
			(7, typeof(UUIText)),
			(8, typeof(UUIButtonComponent)),
			(9, typeof(UUIButtonComponent)),
			(10, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)>
		{
			(4, new Action(OnClickRightButton)),
			(3, new Action(OnClickLeftButton)),
			(8, new Action(OnClickMidButton)),
			(9, new Action(OnClickLeftButton))
		};
	}

	private TableTextArgNew GetExchangeTableText(int selectValue)
	{
		return new TableTextArgNew(TextConfig.Instance.GetTextContentIdById("UseCount"), new _003C_003Ez__ReadOnlySingleElementList<object>(selectValue));
	}

	private void ValueChangeFunction(int selectValue)
	{
		if (AcquireData.GetRemainItemCount() > 0)
		{
			AcquireData.SetAmount(selectValue);
		}
		else
		{
			AcquireData.SetAmount(0);
		}
	}

	private void InitNumberSelect()
	{
		NumberSelect = new NumberSelectComponent(GetItem(10));
		int maxAmount = AcquireData.GetMaxAmount();
		INumberSelectData data = new INumberSelectData
		{
			MaxNumber = maxAmount,
			GetExchangeTableText = GetExchangeTableText,
			ValueChangeFunction = ValueChangeFunction
		};
		if (CheckIfGiftItem())
		{
			NumberSelect.SetLimitMaxValue(CommonConfig.Instance.GetGiftMaxNineNineNine());
		}
		NumberSelect.Init(data);
	}

	private bool CheckIfGiftItem()
	{
		int configId = AcquireData.GetConfigId();
		if (configId == 0)
		{
			return false;
		}
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(configId);
		if (itemConfigData == null)
		{
			return false;
		}
		return itemConfigData.ItemType == InventoryDefine.EItemType.Gift;
	}

	protected override void OnStart()
	{
		AcquireData = OpenParam as AcquireData;
		ItemNameText = GetText(5);
		RightButtonText = GetText(7);
		TitleText = GetText(2);
		InitNumberSelect();
		GenericScrollView = new GenericScrollView<CommonItemSmallItemGrid>(GetScrollViewWithScrollbar(0), CreatePropItem, GetItem(1));
		List<TItem> itemData = AcquireData.GetItemData();
		GenericScrollView.RefreshByData(itemData);
		RefreshButtonState();
		RefreshByAcquireData();
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<AcquireData>(EEventName.RefreshAcquireView, Refresh);
		EventSystem.Instance.Add(EEventName.OnShowRewardView, (Action)OnShowRewardView);
		EventSystem.Instance.Add<EUiViewName, int>(EEventName.CloseView, OnCloseView);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove(EEventName.RefreshAcquireView, (Delegate)new Action<AcquireData>(Refresh));
		EventSystem.Instance.Remove(EEventName.OnShowRewardView, (Action)OnShowRewardView);
		EventSystem.Instance.Remove(EEventName.CloseView, (Delegate)new Action<EUiViewName, int>(OnCloseView));
	}

	private void OnShowRewardView()
	{
		ChildPopView?.HidePopView();
	}

	private void OnCloseView(EUiViewName viewName, int i)
	{
		if (viewName == EUiViewName.CommonRewardView || viewName == EUiViewName.CompositeRewardView || viewName == EUiViewName.ExploreRewardView)
		{
			ChildPopView?.ShowPopView();
		}
	}

	private void Refresh(AcquireData acquireData)
	{
		if (acquireData.GetRemainItemCount() <= 0)
		{
			CloseMe();
			return;
		}
		AcquireData = acquireData;
		List<TItem> itemData = AcquireData.GetItemData();
		GenericScrollView.RefreshByData(itemData);
		RefreshButtonState();
		RefreshByAcquireData();
		NumberSelect.Refresh(AcquireData.GetRemainItemCount());
	}

	protected void RefreshButtonState()
	{
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_0124: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Unknown result type (might be due to invalid IL or missing references)
		//IL_0139: Unknown result type (might be due to invalid IL or missing references)
		//IL_013e: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0163: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0112: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		Func<UniTask>? leftButtonFunction = AcquireData.GetLeftButtonFunction();
		Func<UniTask> rightButtonFunction = AcquireData.GetRightButtonFunction();
		UUIButtonComponent button = GetButton(3);
		UUIButtonComponent button2 = GetButton(4);
		UUIButtonComponent button3 = GetButton(8);
		UUIButtonComponent button4 = GetButton(9);
		if (leftButtonFunction == null && rightButtonFunction == null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(true);
			return;
		}
		EAcquireViewType acquireViewType = AcquireData.GetAcquireViewType();
		((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
		((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(false);
		if (acquireViewType == EAcquireViewType.OpenNextGift)
		{
			((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(true);
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(false);
		}
		else
		{
			((ULGUIBehaviour)button4).RootUIComp.Get().SetUIActive(false);
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(true);
			((ULGUIBehaviour)button2).RootUIComp.Get().SetUIActive(true);
			((ULGUIBehaviour)button3).RootUIComp.Get().SetUIActive(false);
		}
	}

	private ILayoutItem<CommonItemSmallItemGrid> CreatePropItem(object data, UUIItem uiItem, int index)
	{
		CommonItemSmallItemGrid commonItemSmallItemGrid = new CommonItemSmallItemGrid();
		commonItemSmallItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		commonItemSmallItemGrid.Refresh((TItem)data);
		return new LayoutItem<CommonItemSmallItemGrid>
		{
			Key = index,
			Value = commonItemSmallItemGrid
		};
	}

	private void RefreshAmount()
	{
		bool flag = AcquireData.GetAcquireViewType() == EAcquireViewType.SelectAmount;
		((UUIItem)ItemNameText).SetUIActive(flag);
		if (flag)
		{
			ItemNameText.SetText(AcquireData.GetNameText(), true);
			LguiUtil.Instance.SetLocalText(TitleText, "AcquireOpenCount");
		}
		else
		{
			LguiUtil.Instance.SetLocalText(TitleText, "AcquireGetReward");
		}
	}

	private void RefreshButton()
	{
		string leftButtonTextTableId = AcquireData.GetLeftButtonTextTableId();
		LguiUtil.Instance.SetLocalText(LeftButtonText, leftButtonTextTableId ?? "AcquireCancel");
		string rightButtonTextTableId = AcquireData.GetRightButtonTextTableId();
		LguiUtil.Instance.SetLocalText(RightButtonText, rightButtonTextTableId ?? "AcquireConfirm");
	}

	private void RefreshByAcquireData()
	{
		RefreshAmount();
		RefreshButton();
	}

	protected override void OnBeforeDestroy()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Func<UniTask> midButtonFunction = AcquireData.GetMidButtonFunction();
		if (midButtonFunction != null)
		{
			UniTaskExtensions.Forget(midButtonFunction());
		}
		InventoryModel.Instance.SetAcquireData(null);
		ItemNameText = null;
		GenericScrollView.ClearChildren();
		GenericScrollView = null;
		LeftButtonText = null;
		RightButtonText = null;
		TitleText = null;
		AcquireData = null;
	}

	private void ClickClose()
	{
		CloseMe();
	}

	private void OnClickLeftButton()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Func<UniTask> leftButtonFunction = AcquireData.GetLeftButtonFunction();
		if (leftButtonFunction != null)
		{
			UniTaskExtensions.Forget(leftButtonFunction());
		}
		else
		{
			ClickClose();
		}
	}

	private void OnClickRightButton()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		Func<UniTask> rightButtonFunction = AcquireData.GetRightButtonFunction();
		if (rightButtonFunction != null)
		{
			UniTaskExtensions.Forget(rightButtonFunction());
		}
		else
		{
			ClickClose();
		}
	}

	private void OnClickMidButton()
	{
		ClickClose();
	}
}
