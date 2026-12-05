using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleExpItemGridComponent : UiPanelBase
{
	protected GenericScrollViewNew<RoleLevelUpCostMediumItemGrid, ISelectedData>? ScrollView;

	private List<ISelectedData>? DataList;

	private int MoneyId;

	private int NeedMoney;

	private ButtonItem? ButtonItem;

	private EAutoButtonState AutoButtonState;

	private bool IsMoneyEnough;

	private readonly Action LevelUpClickCallBack;

	private readonly Action AutoBtnClick;

	private readonly Action<int> ItemClickCallBack;

	private readonly Action<int> ItemReduceCallBack;

	private readonly Func<int, bool> CanItemLongPress;

	private readonly Func<int, bool> CanItemReduceLongPress;

	public EUiViewName? BelongView;

	public RoleExpItemGridComponent(Action levelUpClickCallBack, Action autoBtnClick, Action<int> itemClickCallBack, Action<int> itemReduceCallBack, Func<int, bool> canItemLongPress, Func<int, bool> canItemReduceLongPress, EUiViewName? belongView = null)
	{
		LevelUpClickCallBack = levelUpClickCallBack;
		AutoBtnClick = autoBtnClick;
		ItemClickCallBack = itemClickCallBack;
		ItemReduceCallBack = itemReduceCallBack;
		CanItemLongPress = canItemLongPress;
		CanItemReduceLongPress = canItemReduceLongPress;
		BelongView = belongView;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(7, typeof(UUITexture)),
			(8, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIScrollViewWithScrollbarComponent)),
			(3, typeof(UUIButtonComponent)),
			(9, typeof(UUIText)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(15, typeof(UUIText))
		};
		BtnBindInfo = new List<(int, Delegate)> { (3, new Action(OnClickAutoButton)) };
	}

	protected override void OnStart()
	{
		ButtonItem = new ButtonItem(GetItem(11));
		ButtonItem.SetFunction((int _) =>
		{
			LevelUpClickCallBack();
		});
		UUIScrollViewWithScrollbarComponent scrollViewWithScrollbar = GetScrollViewWithScrollbar(5);
		ScrollView = new GenericScrollViewNew<RoleLevelUpCostMediumItemGrid, ISelectedData>(scrollViewWithScrollbar, InitItem);
	}

	private RoleLevelUpCostMediumItemGrid InitItem()
	{
		RoleLevelUpCostMediumItemGrid roleLevelUpCostMediumItemGrid = new RoleLevelUpCostMediumItemGrid();
		roleLevelUpCostMediumItemGrid.BindLongPress(LongPressButtonItem.ELongPressConfigId.LongPressOne, OnExtendToggleStateChanged);
		roleLevelUpCostMediumItemGrid.BindOnCanExecuteChange((object? _1, bool _2, EToggleState _3) => false);
		roleLevelUpCostMediumItemGrid.BindReduceLongPress(OnReduceButtonCallback);
		return roleLevelUpCostMediumItemGrid;
	}

	private void OnExtendToggleStateChanged(bool isShortPress, ItemGridBase itemGrid, object data)
	{
		int itemId = ((ISelectedData)data).ItemId;
		if (isShortPress || CanItemLongPress(itemId))
		{
			ItemClickCallBack(itemId);
		}
	}

	private void OnReduceButtonCallback(bool isShortPress, MediumItemGrid mediumItemGrid, object? data)
	{
		int itemId = ((ISelectedData)data).ItemId;
		if (CanItemReduceLongPress(itemId))
		{
			ItemReduceCallBack(itemId);
		}
	}

	public void Update(List<ISelectedData> dataList, int moneyId, int needMoney)
	{
		UpdateByDataList(dataList);
		UpdateMoney(moneyId, needMoney);
	}

	public void UpdateByDataList(List<ISelectedData> dataList)
	{
		DataList = dataList;
		ScrollView.RefreshByData(DataList);
		UpdateAutoButtonState();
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

	public void UpdateAutoButtonState()
	{
		if (DataList == null)
		{
			AutoButtonState = EAutoButtonState.AutoAdd;
			return;
		}
		foreach (ISelectedData data in DataList)
		{
			if (data.SelectedCount > 0)
			{
				AutoButtonState = EAutoButtonState.Clear;
				return;
			}
		}
		AutoButtonState = EAutoButtonState.AutoAdd;
	}

	public EAutoButtonState GetAutoButtonState()
	{
		return AutoButtonState;
	}

	public List<ISelectedData>? GetDataList()
	{
		return DataList;
	}

	public void SetMaxItemActive(bool bActive)
	{
		GetItem(12).SetUIActive(bActive);
	}

	public void SetLockItemActive(bool bActive)
	{
		GetItem(13).SetUIActive(bActive);
	}

	public void SetButtonItemActive(bool bActive)
	{
		ButtonItem.SetActive(bActive);
	}

	public void SetMaxText(string textId)
	{
	}

	public void SetLockText(string textId)
	{
	}

	public void SetButtonItemText(string textId)
	{
		ButtonItem.SetLocalText(textId);
	}

	public void SetAutoButtonText(string textId)
	{
		GetText(15).ShowTextNew(textId);
	}

	public GenericScrollViewNew<RoleLevelUpCostMediumItemGrid, ISelectedData>? GetGenericScrollView()
	{
		return ScrollView;
	}

	private void OnClickAutoButton()
	{
		AutoBtnClick();
	}
}
