using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleBackgroundMusicSwitchItem : UiPanelBase
{
	private enum EComponentDefine
	{
		SwitchToggle,
		DescText,
		RoleIconTexture
	}

	public RoleDataBase? RoleData;

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIExtendToggle));
		num2++;
		span[num2] = (1, typeof(UUIText));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		UUIExtendToggle? extendToggle = GetExtendToggle(0);
		((UUISelectableComponent)extendToggle).SetSelfInteractive(false);
		((UUISelectableComponent)extendToggle).SetCanClickWhenDisable(true);
		extendToggle.OnPointUpCallBack.Bind((Action<EToggleState>)OnPointUpCallBackInternal);
		EventSystem.Instance.Add<int, bool>(EEventName.OnRoleBackgroundMusicEnabledChanged, OnRoleBackgroundMusicEnabledChanged);
	}

	protected override void OnBeforeDestroy()
	{
		EventSystem.Instance.Remove<int, bool>(EEventName.OnRoleBackgroundMusicEnabledChanged, OnRoleBackgroundMusicEnabledChanged);
	}

	public void RefreshByRoleData(RoleDataBase roleData)
	{
		RoleData = roleData;
		Refresh();
	}

	public void Refresh()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData != null)
		{
			SetRoleIcon("", GetTexture(2), RoleData.GetRoleId());
			UUIExtendToggle? extendToggle = GetExtendToggle(0);
			EToggleState val = (EToggleState)(RoleData.GetBackgroundMusicEnabled() ? 1 : 0);
			extendToggle.SetToggleState(val, false, false, false);
		}
	}

	private void OnPointUpCallBackInternal(EToggleState state)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData != null && !RoleData.IsTrialRole())
		{
			if ((int)state == 1)
			{
				RoleController.Instance.RoleOperateSelfBgmRequest(RoleData.GetDataId(), enabled: false);
			}
			else if ((int)state == 0)
			{
				RoleController.Instance.RoleOperateSelfBgmRequest(RoleData.GetDataId(), enabled: true);
			}
		}
	}

	private void OnRoleBackgroundMusicEnabledChanged(int roleDataId, bool _)
	{
		if (RoleData != null && RoleData.GetDataId() == roleDataId)
		{
			Refresh();
		}
	}
}
