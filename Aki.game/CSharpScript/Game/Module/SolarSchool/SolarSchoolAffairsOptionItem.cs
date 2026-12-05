using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolAffairsOptionItem : GridProxyAbstract<int>
{
	private class EComponents
	{
		public const int TogOption = 0;

		public const int TxtContent = 1;
	}

	public Action<int, int>? OnClickChoiceBack;

	public Func<bool>? CanSelectFunc;

	private int OptionId;

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnTogOptionStateChanged));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanChoiceChange);
	}

	private bool OnCanChoiceChange()
	{
		return CanSelectFunc?.Invoke() ?? true;
	}

	public override void Refresh(int optionId, bool isSelected, int gridIndex)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		OptionId = optionId;
		Nullable affairsOption = SolarSchoolConfig.Instance.GetAffairsOption(OptionId);
		if (affairsOption.HasValue)
		{
			LguiUtil instance = LguiUtil.Instance;
			UUIText? text = GetText(1);
			SolarSchoolAffairsOption value = affairsOption.Value;
			instance.SetLocalTextNew(text, value.DescKey);
			SetToggleState(isSelected);
		}
	}

	public override object GetKey(int data, int displayIndex)
	{
		return data;
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(state: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(state: false);
	}

	private void SetToggleState(bool state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(state ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void OnTogOptionStateChanged(EToggleState state)
	{
		OnClickChoiceBack?.Invoke(GridIndex, OptionId);
	}
}
