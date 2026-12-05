using System;
using System.Collections.Generic;
using CSharpScript.Game.Module.AutoAttach;
using UnrealEngine;

public class CalabashGrid : AutoAttachItem<CalabashGridData>
{
	public Action<int>? ButtonFunction;

	public Func<bool>? CheckToggleCanClick;

	public UCurveFloat? ItemCurve;

	private bool LevelReach;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUIItem)),
			(2, typeof(UUIItem)),
			(3, typeof(UUIText)),
			(4, typeof(UUIItem)),
			(5, typeof(UUIItem)),
			(6, typeof(UUISprite)),
			(7, typeof(UUISprite)),
			(8, typeof(UUIItem)),
			(9, typeof(UUIExtendToggle)),
			(10, typeof(UUIItem)),
			(11, typeof(UUIItem)),
			(12, typeof(UUIItem)),
			(13, typeof(UUIItem))
		};
		BtnBindInfo = new List<(int, Delegate)> { (9, new Action<EToggleState>(SelectedItem)) };
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(9);
		if (extendToggle != null)
		{
			extendToggle.CanExecuteChange.Bind((Func<bool>)CheckCanClick);
		}
	}

	private bool CheckCanClick()
	{
		if (CheckToggleCanClick != null)
		{
			return CheckToggleCanClick();
		}
		return true;
	}

	protected override void OnRefreshItem(CalabashGridData data)
	{
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		int level = data.Level;
		ECalabashRewardState receiveRewardStateByLevel = CalabashModel.Instance.GetReceiveRewardStateByLevel(level);
		bool levelReach = (LevelReach = CalabashModel.Instance.GetCalabashLevel() >= level);
		GetItem(4).SetUIActive(receiveRewardStateByLevel == ECalabashRewardState.CanReceive);
		GetItem(8).SetUIActive(receiveRewardStateByLevel == ECalabashRewardState.HasReceived);
		if (data.IsMaxLevel)
		{
			GetItem(5).SetUIActive(false);
		}
		else
		{
			GetItem(5).SetUIActive(true);
			int maxExp = data.MaxExp;
			int overFlowExp = data.OverFlowExp;
			GetSprite(6).SetFillAmount((float)overFlowExp / (float)maxExp);
			GetSprite(7).SetFillAmount((float)data.LimitExp / (float)maxExp);
		}
		bool currentSelectedState = GetCurrentSelectedState();
		UUIExtendToggle? extendToggle = GetExtendToggle(9);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(currentSelectedState ? 1 : 0), false, false, false);
		}
		SetSelectState(currentSelectedState);
		RefreshLevelText(level);
		RefreshLevelTextColor(currentSelectedState, levelReach);
		RefreshSpecialUi(level, levelReach);
		RefreshSpecialActiveEffectItem(levelReach, data.IsMaxLevel);
	}

	private void RefreshSpecialReachItem(int level, bool levelReach)
	{
		bool uIActive = levelReach;
		UUIItem? item = GetItem(10);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshSpecialActiveEffectItem(bool levelReach, bool isMaxLevel)
	{
		UUIItem? item = GetItem(12);
		if (item != null)
		{
			item.SetUIActive(levelReach & isMaxLevel);
		}
		UUIItem? item2 = GetItem(13);
		if (item2 != null)
		{
			item2.SetUIActive(levelReach & isMaxLevel);
		}
	}

	private void RefreshSpecialInActiveItem(int level, bool levelReach)
	{
		bool uIActive = !levelReach;
		UUIItem? item = GetItem(11);
		if (item != null)
		{
			item.SetUIActive(uIActive);
		}
	}

	private void RefreshSpecialUi(int level, bool levelReach)
	{
		if (!CalabashConfig.Instance.GetCalabashConfigByLevel(level).HasValue)
		{
			RefreshSpecialReachItem(0, levelReach);
			RefreshSpecialInActiveItem(0, levelReach);
		}
		else
		{
			RefreshSpecialReachItem(level, levelReach);
			RefreshSpecialInActiveItem(level, levelReach);
		}
	}

	private void RefreshLevelText(int level)
	{
		UUIText text = GetText(3);
		if (text != null)
		{
			text.SetText(level.ToString(), true);
		}
	}

	private void RefreshLevelTextColor(bool isSelected, bool levelReach)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		UUIText text = GetText(3);
		if (text != null)
		{
			bool flag = !(isSelected | levelReach);
			Nullable val = ((UUIItem)text).changeColor;
			((UUIItem)text).SetChangeColor(flag, ref val);
		}
	}

	private void SelectedItem(EToggleState toggleState)
	{
		ButtonFunction?.Invoke(CurrentShowItemIndex);
	}

	public override void OnSelect()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		SetSelectState(isSelected: true);
		SelectedItem((EToggleState)1);
		UUIExtendToggle? extendToggle = GetExtendToggle(9);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, false, false, false);
		}
		RefreshLevelTextColor(isSelected: true, LevelReach);
	}

	protected override void OnUnSelect()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		SetSelectState(isSelected: false);
		bool flag = true;
		if (GetCurrentSelectedState())
		{
			flag = false;
		}
		UUIExtendToggle? extendToggle = GetExtendToggle(9);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, false, flag, false);
		}
		RefreshLevelTextColor(isSelected: false, LevelReach);
	}

	public void SetSelectState(bool isSelected)
	{
	}

	protected override void OnMoveItem()
	{
	}

	public CalabashGrid()
		: base((AActor?)null)
	{
	}
}
