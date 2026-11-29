using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FarmGoldDropDownItem : GridProxyAbstract<FarmGoldDifficulty>
{
	private enum EComponents
	{
		Text,
		Toggle
	}

	private Action<int, int>? Callback;

	private Nullable Data;

	private FarmGoldData? ActivityData;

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
		span2[num] = (1, new Action<EToggleState>(OnClickItem));
		BtnBindInfo = list2;
	}

	private void OnClickItem(EToggleState toggleState)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (Data.HasValue)
		{
			Action<int, int>? callback = Callback;
			if (callback != null)
			{
				FarmGoldDifficulty value = Data.Value;
				callback(value.Id, GridIndex);
			}
		}
	}

	public void SetClickCallback(Action<int, int>? callback)
	{
		Callback = callback;
	}

	public void SetActivityData(FarmGoldData data)
	{
		ActivityData = data;
	}

	public override void Refresh(FarmGoldDifficulty config, bool isSelected, int gridIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Data = config;
		GridIndex = gridIndex;
		GetText(0).SetText(ActivityData.GetDifficultTogText(config.Id), true);
		SetToggleState(isSelected);
	}

	private void SetToggleState(bool isSelected)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EToggleState val = (EToggleState)(isSelected ? 1 : 0);
		GetExtendToggle(1).SetToggleState(val, false, false, false);
	}

	public override void OnSelected(bool fireEvent)
	{
		SetToggleState(isSelected: true);
	}

	public override void OnDeselected(bool fireEvent)
	{
		SetToggleState(isSelected: false);
	}
}
