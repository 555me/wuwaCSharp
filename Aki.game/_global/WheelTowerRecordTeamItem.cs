using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerRecordTeamItem : GridProxyAbstract<int>
{
	private int NumberFirst;

	private int NumberSecond;

	public Action<int>? OnToggleClickCallback;

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUIText));
		num2++;
		span[num2] = (3, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnToggleClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).bLockStateOnSelect = true;
	}

	public override void Refresh(int data, bool isSelected, int gridIndex)
	{
		int num = gridIndex + 1;
		LguiUtil.Instance.SetLocalTextNew(GetText(2), "WheelTower_Team_Name", new _003C_003Ez__ReadOnlySingleElementList<object>(num));
		NumberFirst = num / 10;
		NumberSecond = num % 10;
		if (NumberFirst == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "WheelTower_Team_Number", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { NumberFirst, NumberSecond }));
		}
		else
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText($"<color=#ffffff>{NumberFirst}{NumberSecond}</color>", true);
			}
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(3), "WheelTower_Team_Score", new _003C_003Ez__ReadOnlySingleElementList<object>(data));
	}

	public override void OnSelected(bool fireEvent)
	{
		UUIText? text = GetText(1);
		if (text != null)
		{
			text.SetText($"{NumberFirst}{NumberSecond}", true);
		}
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		if (NumberFirst == 0)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(1), "WheelTower_Team_Number", new _003C_003Ez__ReadOnlyArray<object>(new object[2] { NumberFirst, NumberSecond }));
		}
		else
		{
			UUIText? text = GetText(1);
			if (text != null)
			{
				text.SetText($"<color=#ffffff>{NumberFirst}{NumberSecond}</color>", true);
			}
		}
		SetToggleState(state: false);
	}

	private void OnToggleClick(EToggleState state)
	{
		OnToggleClickCallback?.Invoke(GridIndex);
	}

	public void SetToggleState(bool state)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(state ? 1 : 0), false, false, false);
		}
	}
}
