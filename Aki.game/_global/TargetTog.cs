using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TargetTog : UiPanelBase
{
	private bool IsUnLock;

	public ETarget? Target;

	public Action? OnClickToggleBack;

	public Func<ETarget, bool>? CanToggleChange;

	public UUIExtendToggle GetTog => GetExtendToggle(0);

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTogClick));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)(() => CanToggleChange == null || !Target.HasValue || CanToggleChange(Target.Value)));
	}

	public void RefreshTog(ETarget target, bool isUnLock)
	{
		Target = target;
		IsUnLock = isUnLock;
		GetItem(1).SetUIActive(IsUnLock);
		GetItem(2).SetUIActive(!IsUnLock);
	}

	private void OnTogClick(EToggleState toggleState)
	{
		OnClickToggleBack?.Invoke();
	}

	public void SetRedDotShow(bool isShow)
	{
		GetItem(3).SetUIActive(isShow);
	}
}
