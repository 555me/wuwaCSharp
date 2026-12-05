using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class BattlePassTaskTabItem : UiPanelBase, IGridProxy<EBattlePassTaskUpdateState>
{
	private enum EComponents
	{
		TitleText,
		TimeText,
		ExtendToggle,
		RedDot
	}

	private ERedDotName? RedDotName;

	protected Action<int>? SelectedCallBack;

	protected Func<int, bool>? OnCanExecuteChange;

	public IScrollViewDelegate<IGridProxy<EBattlePassTaskUpdateState>, EBattlePassTaskUpdateState>? ScrollViewDelegate { get; set; }

	public int GridIndex { get; set; }

	public int DisplayIndex { get; set; }

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (2, new Action<EToggleState>(ToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(2).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	private bool CanExecuteChange()
	{
		return OnCanExecuteChange?.Invoke(GridIndex) ?? true;
	}

	private void ToggleClick(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			SelectedCallBack?.Invoke(GridIndex);
		}
	}

	public void SetForceSwitch(EToggleState state, bool bFire = false)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GetExtendToggle(2).SetToggleState(state, bFire, false, false);
	}

	public void SetSelectedCallBack(Action<int> callback)
	{
		SelectedCallBack = callback;
	}

	public void SetCanExecuteChange(Func<int, bool> callback)
	{
		OnCanExecuteChange = callback;
	}

	public void Refresh(EBattlePassTaskUpdateState data, bool isSelected, int gridIndex)
	{
		UpdateView(data);
	}

	public object GetKey(EBattlePassTaskUpdateState data, int gridIndex)
	{
		return data;
	}

	public void Clear()
	{
		UnBindRedDot();
	}

	public void OnSelected(bool fireEvent)
	{
	}

	public void OnDeselected(bool fireEvent)
	{
	}

	public void OnSelected()
	{
	}

	public void OnDeselected()
	{
	}

	public void UpdateView(EBattlePassTaskUpdateState type)
	{
		UUIText text = GetText(0);
		BattlePassModel instance = BattlePassModel.Instance;
		long num = instance.GetBattlePassEndTime();
		switch (type)
		{
		case EBattlePassTaskUpdateState.Always:
			RedDotName = ERedDotName.BattlePassAlwaysTaskTab;
			LguiUtil.Instance.SetLocalTextNew(text, "Text_BattlePassAwalsTask_Text");
			break;
		case EBattlePassTaskUpdateState.EveryDay:
			num = Math.Min(num, instance.GetDayEndTime());
			LguiUtil.Instance.SetLocalText(text, "BattlePassDayTask");
			RedDotName = ERedDotName.BattlePassDayTaskTab;
			break;
		case EBattlePassTaskUpdateState.EveryWeek:
			num = Math.Min(num, instance.GetWeekEndTime());
			LguiUtil.Instance.SetLocalText(text, "BattlePassWeekTask");
			RedDotName = ERedDotName.BattlePassWeekTaskTab;
			break;
		}
		UUIText text2 = GetText(1);
		double num2 = TimeUtil.Instance.CalculateHourGapBetweenNow(num, isFuture: true);
		int num3 = (int)Math.Floor(num2 / TimeUtil.Instance.OneDayHourCount);
		int num4 = (int)Math.Floor(num2 - (double)num3 * TimeUtil.Instance.OneDayHourCount);
		if (num3 > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, "Text_BattlePassRefreshTime1_Text", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { num3, num4 }));
		}
		else if (num4 > 0)
		{
			LguiUtil.Instance.SetLocalTextNew(text2, "Text_BattlePassRefreshTime2_Text", new _003C_003Ez__ReadOnlySingleElementList<object>(num4));
		}
		else
		{
			LguiUtil.Instance.SetLocalTextNew(text2, "Text_BattlePassRefreshTime3_Text");
		}
		BindRedDot();
	}

	private void BindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.BindRedDot(RedDotName.Value, GetItem(3));
		}
	}

	public void UnBindRedDot()
	{
		if (RedDotName.HasValue)
		{
			RedDotController.Instance.UnBindRedDot(RedDotName.Value);
			RedDotName = null;
		}
	}
}
