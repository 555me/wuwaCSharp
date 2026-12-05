using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;

public class PinballRoleAttributeTabItem : UiPanelBase
{
	private enum EComponent
	{
		ItemToggle,
		NameText
	}

	protected IPinballRoleAttributeTabItemData? Data;

	public Action<EPinballRoleAttributeTabIndex>? OnSelectedDelegate;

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
		span2[num] = (0, (Action<EToggleState>)((EToggleState _) =>
		{
			OnSelectedInternal();
		}));
		BtnBindInfo = list2;
	}

	public void Refresh(IPinballRoleAttributeTabItemData data)
	{
		Data = data;
		OnSelectedDelegate = data.OnSelectedDelegate;
		RefreshSelectState(bJumpToLastFrame: true);
	}

	public void RefreshSelectState(bool bJumpToLastFrame)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IPinballRoleAttributeTabItemData? data = Data;
		EToggleState val = (EToggleState)((data != null && data.IsSelected) ? 1 : 0);
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		if (extendToggle != null)
		{
			extendToggle.SetToggleState(val, false, false, bJumpToLastFrame);
		}
	}

	private void OnSelectedInternal()
	{
		EPinballRoleAttributeTabIndex? ePinballRoleAttributeTabIndex = Data?.TabIndex;
		if (ePinballRoleAttributeTabIndex.HasValue)
		{
			OnSelectedDelegate?.Invoke(ePinballRoleAttributeTabIndex.Value);
		}
	}
}
