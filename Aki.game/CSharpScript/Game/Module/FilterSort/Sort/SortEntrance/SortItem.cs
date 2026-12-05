using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.FilterSort.Sort.SortEntrance;

internal class SortItem : GridProxyAbstract<ISortData>
{
	private enum ESortItemDefine
	{
		Name,
		Toggle
	}

	private ISortData? SortData;

	private string Name = "";

	private TSortItemToggleEvent? ToggleFunction;

	private TCanExecuteChange? CanExecuteChangeInternal;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(ToggleEvent));
		BtnBindInfo = list2;
	}

	private void ToggleEvent(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			ToggleFunction?.Invoke(SortData.RuleId, Name);
		}
	}

	protected override void OnStart()
	{
		GetExtendToggle(1).CanExecuteChange.Bind((Func<bool>)CanExecuteChange);
	}

	private bool CanExecuteChange()
	{
		if (CanExecuteChangeInternal != null)
		{
			return CanExecuteChangeInternal(SortData.RuleId);
		}
		return true;
	}

	private void SetName()
	{
		Name = SortConfig.Instance.GetSortRuleName(SortData.RuleId, SortData.DataType);
		GetText(0).SetText(Name, true);
	}

	private void SetDefaultToggleState(bool bSelected)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		EToggleState val = (EToggleState)(bSelected ? 1 : 0);
		extendToggle.SetToggleStateForce(val, false, false, false);
	}

	public void SetToggleFunction(TSortItemToggleEvent toggleFunction)
	{
		ToggleFunction = toggleFunction;
	}

	public void SetCanExecuteChange(TCanExecuteChange callback)
	{
		CanExecuteChangeInternal = callback;
	}

	public void SetToggleStateForce(bool bSelected)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(1);
		EToggleState val = (EToggleState)(bSelected ? 1 : 0);
		extendToggle.SetToggleStateForce(val, false, false, false);
	}

	public override void Refresh(ISortData data, bool isSelected, int gridIndex)
	{
		SortData = data;
		SetName();
		SetDefaultToggleState(SortData.SelectedRule == SortData.RuleId);
	}

	public override object GetKey(ISortData data, int displayIndex)
	{
		return data.RuleId;
	}
}
