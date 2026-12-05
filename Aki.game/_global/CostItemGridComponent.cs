using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Module.RoleUi.RoleBreach;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class CostItemGridComponent : UiPanelBase
{
	private enum EComponent
	{
		AddMaterialText,
		PanelButton,
		ConditionButton,
		AutoButton,
		LoopItem,
		ScrollView,
		CostRootItem,
		ConsumeTexture,
		ConsumeText,
		ConditionText,
		MaterialRootItem,
		StrengthItem,
		MaxItem,
		LockItem,
		TopButtons,
		AutoButtonText,
		LockText,
		LockTipButton
	}

	protected GenericScrollView<CostMediumItemGrid>? ScrollView;

	private List<ISelectedData>? DataList;

	private int MoneyId;

	private int NeedMoney;

	private ButtonItem? ButtonItem;

	private bool IsMoneyEnough;

	private readonly Action<int> LevelUpClickCallBack;

	private readonly Action? LockTipClickCallBack;

	public readonly EUiViewName? BelongView;

	public CostItemGridComponent(UUIItem uiItem, Action<int> levelUpClickCallBack, Action? lockTipClickCallBack = null, EUiViewName? belongView = null)
	{
		LevelUpClickCallBack = levelUpClickCallBack;
		LockTipClickCallBack = lockTipClickCallBack;
		BelongView = belongView;
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 12;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (7, typeof(UUITexture));
		num2++;
		span[num2] = (8, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		num2++;
		span[num2] = (5, typeof(UUIScrollViewWithScrollbarComponent));
		num2++;
		span[num2] = (3, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (9, typeof(UUIText));
		num2++;
		span[num2] = (11, typeof(UUIItem));
		num2++;
		span[num2] = (12, typeof(UUIItem));
		num2++;
		span[num2] = (13, typeof(UUIItem));
		num2++;
		span[num2] = (15, typeof(UUIText));
		num2++;
		span[num2] = (16, typeof(UUIText));
		num2++;
		span[num2] = (17, typeof(UUIButtonComponent));
		ComponentRegisterInfos = list;
		if (LockTipClickCallBack != null)
		{
			BtnBindInfo.Add((17, LockTipClickCallBack));
		}
	}

	protected override void OnStart()
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		ButtonItem = new ButtonItem(GetItem(11));
		ButtonItem.SetFunction(LevelUpClickCallBack);
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		ScrollView = new GenericScrollView<CostMediumItemGrid>(scrollViewWithScrollbar, InitItem, GetItem(4));
		UUIButtonComponent? button = GetButton(17);
		if (button != null)
		{
			((ULGUIBehaviour)button).RootUIComp.Get().SetUIActive(LockTipClickCallBack != null);
		}
	}

	private ILayoutItem<CostMediumItemGrid>? InitItem(object data, UUIItem uiItem, int index)
	{
		CostMediumItemGrid costMediumItemGrid = new CostMediumItemGrid();
		costMediumItemGrid.Initialize(((UActorComponent)uiItem).GetOwner());
		costMediumItemGrid.Refresh((ISelectedData)data, isSelected: false, index);
		costMediumItemGrid.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
		costMediumItemGrid.BindOnExtendToggleRelease(OnExtendToggleStateChanged);
		return new LayoutItem<CostMediumItemGrid>
		{
			Key = index,
			Value = costMediumItemGrid
		};
	}

	private void OnExtendToggleStateChanged(MediumItemGridExtendCallback callbackParameter)
	{
		ISelectedData selectedData = (ISelectedData)callbackParameter.Data;
		ItemController.Instance.OpenItemTipsByItemId(selectedData.ItemId);
		ComposeModel.Instance.ComposeSelectItem = selectedData;
		ComposeModel.Instance.ComposeSkipSourceView = BelongView;
		InventoryModel.Instance.SetItemNeedCount(selectedData.Count - selectedData.SelectedCount);
	}

	public void Update(List<ISelectedData> dataList, int moneyId, int needMoney)
	{
		UpdateByDataList(dataList);
		UpdateMoney(moneyId, needMoney);
	}

	public void UpdateByDataList(List<ISelectedData> dataList)
	{
		DataList = dataList;
		ScrollView.RefreshByData(dataList);
	}

	public void UpdateMoney(int moneyId, int needMoney)
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		MoneyId = moneyId;
		NeedMoney = needMoney;
		SetItemIcon(GetTexture(7), MoneyId);
		UUIText text = GetText(8);
		text.SetText(NeedMoney.ToString(), true);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(MoneyId);
		IsMoneyEnough = itemCountByConfigId >= NeedMoney;
		bool flag = !IsMoneyEnough;
		Nullable val = ((UUIItem)text).changeColor;
		((UUIItem)text).SetChangeColor(flag, ref val);
	}

	public bool GetIsMoneyEnough()
	{
		return IsMoneyEnough;
	}

	public List<ISelectedData>? GetDataList()
	{
		return DataList;
	}

	public void SetMaxItemActive(bool active)
	{
		GetItem(12).SetUIActive(active);
	}

	public void SetLockItemActive(bool active)
	{
		GetItem(13).SetUIActive(active);
	}

	public void SetButtonItemActive(bool active)
	{
		ButtonItem.SetActive(active);
	}

	public void SetLockLocalText(string textId, params object[] args)
	{
		LguiUtil.Instance.SetLocalTextNew(GetText(16), textId, args);
	}

	public void SetButtonItemLocalText(string textId)
	{
		ButtonItem.SetLocalText(textId);
	}

	public void SetButtonItemLocalTextNew(string textId)
	{
		ButtonItem.SetLocalTextNew(textId);
	}

	public void SetButtonItemText(string text)
	{
		ButtonItem.SetText(text);
	}

	public void SetButtonItemInteractive(bool interactive)
	{
		UUIButtonComponent? btn = ButtonItem.GetBtn();
		if (btn != null)
		{
			((UUISelectableComponent)btn).SetSelfInteractive(interactive);
		}
	}
}
