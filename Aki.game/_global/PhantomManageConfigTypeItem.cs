using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class PhantomManageConfigTypeItem : GridProxyAbstract<InventoryDefine.IManageConfigTypeItemData>, IStaticVariableResetter
{
	private enum EComponent
	{
		TextName,
		BtnSelect,
		ItemReddot
	}

	private InventoryDefine.IManageConfigTypeItemData? Data;

	public static PhantomManageConfigViewModel? ViewModel;

	static PhantomManageConfigTypeItem()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		ViewModel = null;
	}

	public static void ResetStaticDefaultValue()
	{
		ViewModel = null;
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
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (1, new Action<EToggleState>(OnClickedSelect));
		BtnBindInfo = list2;
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(false);
		GetExtendToggle(1).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
	}

	public override void Refresh(InventoryDefine.IManageConfigTypeItemData data, bool isSelected, int gridIndex)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		LguiUtil.Instance.SetLocalTextNew(GetText(0), data.Name);
		EToggleState val = (EToggleState)(GetSelectState() ? 1 : 0);
		GetExtendToggle(1).SetToggleState(val, false, false, false);
	}

	public override object GetKey(InventoryDefine.IManageConfigTypeItemData data, int displayIndex)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return data.Type;
	}

	private bool OnCanExecuteChange()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		EToggleState toggleState = GetExtendToggle(1).GetToggleState();
		if (GetSelectState() && (int)toggleState == 1)
		{
			return false;
		}
		return true;
	}

	private void OnClickedSelect(EToggleState toggleState)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null && ViewModel != null && ViewModel.GetSelectType() != Data.Type)
		{
			ViewModel.SetSelectType(Data.Type);
		}
	}

	private bool GetSelectState()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (Data != null && ViewModel != null)
		{
			return ViewModel.GetSelectType() == Data.Type;
		}
		return false;
	}
}
