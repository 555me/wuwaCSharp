using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.FilterSort.Sort.BaseSortGroup;

internal class SortItem : UiPanelBase
{
	private enum ESortItemDefine
	{
		Name,
		Toggle,
		Icon
	}

	private int RuleId;

	private ESortDataType DataType = ESortDataType.Role;

	private string Name = "";

	private TSortItemToggleEvent? ToggleFunction;

	private TCanExecuteChange? CanExecuteChangeInternal;

	public SortItem(UUIItem uiItem)
	{
		CreateThenShowByActor(((UActorComponent)uiItem).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIText));
		num2++;
		span[num2] = (1, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (2, typeof(UUITexture));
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
			ToggleFunction?.Invoke(RuleId, Name);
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
			return CanExecuteChangeInternal(RuleId);
		}
		return true;
	}

	protected override void OnBeforeDestroy()
	{
		((FScriptDelegate)GetExtendToggle(1).CanExecuteChange).Unbind();
	}

	private void SetName()
	{
		Name = SortConfig.Instance.GetSortRuleName(RuleId, DataType);
		GetText(0).SetText(Name, true);
	}

	private void SetTexture()
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		int sortRuleAttributeId = SortConfig.Instance.GetSortRuleAttributeId(RuleId, DataType);
		bool flag = sortRuleAttributeId > 0;
		string text = (flag ? PropertyIndexConfig.Instance.GetPropertyIndexIcon(sortRuleAttributeId) : SortConfig.Instance.GetSortRuleIcon(RuleId, DataType));
		UUITexture texture = GetTexture(2);
		if (StringUtils.IsBlank(text))
		{
			((UUIItem)texture).SetUIActive(false);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		SetTextureByPath(text, texture);
		bool flag2 = flag;
		Nullable val = ((UUIItem)texture).changeColor;
		((UUIItem)texture).SetChangeColor(flag2, ref val);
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

	public void ShowSortItem(int ruleId, ESortDataType dateType, bool bSelected)
	{
		RuleId = ruleId;
		DataType = dateType;
		SetName();
		SetTexture();
		SetToggleStateForce(bSelected);
	}
}
