using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.Inventory;
using FilterDefine;
using UnrealEngine;

public class SettingGridSmall : SettingGridBase
{
	private enum EComponentSmall
	{
		TextName,
		BtnSwitch
	}

	private InventoryDefine.IManageConfigSettingGridData? Data;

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
		span2[num] = (1, new Action<EToggleState>(OnClickedSwitch));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetExtendToggle(1).CanExecuteChange.Bind((Func<bool>)OnCheckCanChange);
	}

	public override void Refresh(InventoryDefine.IManageConfigSettingGridData data, bool isSelected, int gridIndex)
	{
		Data = data;
		if (!CheckShow())
		{
			SetUiActive(visibility: false);
			return;
		}
		SetUiActive(visibility: true);
		((UUISelectableComponent)GetExtendToggle(1)).SetSelfInteractive(data.IsEditing);
		if (data.IsEmpty)
		{
			LguiUtil.Instance.SetLocalTextNew(GetText(0), "PhantomProject_EmptyChose");
			GetExtendToggle(1).SetToggleStateForce((EToggleState)2, false, false, false);
		}
		else
		{
			SetNormalState();
		}
	}

	private bool CheckShow()
	{
		InventoryDefine.IManageConfigSettingGridData data = Data;
		if (data.IsFirst)
		{
			if (data.IsEmpty)
			{
				return !data.IsEditing;
			}
			return false;
		}
		if (!data.IsEditing && !data.IsSelect)
		{
			return false;
		}
		return true;
	}

	private void SetNormalState()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		InventoryDefine.IManageConfigSettingGridData data = Data;
		FilterRule value = FilterConfig.Instance.GetFilterRuleConfig(data.RuleId).Value;
		int filterType = value.FilterType;
		FilterItemData filterItemData = FilterModel.Instance.GetFilterDataFuncByFilterType((FilterDefine.EFilterType)filterType)(new int[1] { data.Value })[0];
		EToggleState val = (EToggleState)(data.IsSelect ? 1 : 0);
		GetExtendToggle(1).SetToggleStateForce((EToggleState)((!data.IsEditing) ? 2 : ((int)val)), false, false, false);
		GetText(0).SetText(filterItemData.Content ?? "", true);
	}

	private bool OnCheckCanChange()
	{
		if (Data != null)
		{
			return Data.IsEditing;
		}
		return false;
	}

	private void OnClickedSwitch(EToggleState state)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Invalid comparison between Unknown and I4
		if (CallbackOnClicked != null)
		{
			CallbackOnClicked(Data, (int)state == 1);
		}
	}
}
