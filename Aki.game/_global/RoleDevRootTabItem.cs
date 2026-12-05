using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleDevRootTabItem : GridProxyAbstract<IRoleDevRootTabData>
{
	private enum EComponent
	{
		Toggle,
		TabName,
		ItemUp,
		ItemFinish
	}

	private int TabIndexInternal;

	public Action<int>? OnClickToggleCallBack;

	public Func<int, EToggleState, bool>? CanClickCallBack;

	public int TabIndex => TabIndexInternal;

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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action<EToggleState>(OnClickToggle));
		BtnBindInfo = list2;
	}

	public override void Refresh(IRoleDevRootTabData data, bool isSelected, int gridIndex)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		TabIndexInternal = gridIndex;
		LguiUtil.Instance.SetLocalTextNew(GetText(1), data.TabName);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)(isSelected ? 1 : 0), false, false, false);
		}
		UUIItem? item = GetItem(2);
		if (item != null)
		{
			item.SetUIActive(data.TabIsUpgrade);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(data.TabIsFinish);
		}
	}

	public override void OnSelected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)1, fireEvent, false, false);
		}
	}

	public override void OnDeselected(bool fireEvent)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState((EToggleState)0, fireEvent, false, false);
		}
	}

	public override object GetKey(IRoleDevRootTabData data, int gridIndex)
	{
		return gridIndex;
	}

	protected override void OnStart()
	{
		GetExtendToggle(0).CanExecuteChange.Bind((Func<bool>)OnCanExecuteChange);
	}

	public void SetToggleState(EToggleState state, bool fireEvent = false)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(state, fireEvent, false, false);
		}
	}

	public EToggleState GetToggleState()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle == null)
		{
			return (EToggleState)0;
		}
		return extendToggle.GetToggleState();
	}

	protected void OnClickToggle(EToggleState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)state == 1)
		{
			OnClickToggleCallBack?.Invoke(TabIndex);
		}
	}

	private bool OnCanExecuteChange()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return CanClickCallBack?.Invoke(TabIndex, GetToggleState()) ?? true;
	}
}
