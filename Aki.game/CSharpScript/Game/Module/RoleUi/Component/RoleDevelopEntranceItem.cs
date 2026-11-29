using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleUi.Component;

public class RoleDevelopEntranceItem : UiPanelBase
{
	private readonly RoleViewAgent RoleViewAgent;

	public RoleDevelopEntranceItem(RoleViewAgent rootViewAgent)
	{
		RoleViewAgent = rootViewAgent;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnRoleBtnClick));
		BtnBindInfo = list2;
	}

	public void RefreshView()
	{
		bool num = FunctionModel.Instance?.IsOpen(10097) ?? false;
		int curSelectRoleId = RoleViewAgent.GetCurSelectRoleId();
		bool flag = RoleViewAgent.GetCurSelectTabName() == EUiTabViewName.RoleAttributeTabView;
		if (!num || !flag || RoleUtils.IsTrialRole(curSelectRoleId))
		{
			RootItem.SetUIActive(false);
			return;
		}
		RootItem.SetUIActive(true);
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		UUITexture texture = GetTexture(1);
		UUITexture texture2 = GetTexture(2);
		if (devTargetRoleId > 0)
		{
			((UUIItem)texture2).SetUIActive(true);
			((UUIItem)texture).SetUIActive(false);
			SetTextureShowUntilLoaded(RoleDevelopModel.Instance.GetDevelopRoleSmallIconPath(), texture2);
		}
		else
		{
			((UUIItem)texture2).SetUIActive(false);
			((UUIItem)texture).SetUIActive(true);
		}
		RefreshNewNotifyItem();
	}

	private void RefreshNewNotifyItem()
	{
		UUIItem item = GetItem(3);
		if (item != null)
		{
			bool uIActive = RoleDevelopModel.Instance.GetRoleDevelopNewState() == ERoleDevelopNewState.New;
			item.SetUIActive(uIActive);
		}
	}

	private void OnRoleBtnClick()
	{
		RoleDevelopModel.Instance.MarkRoleDevelopNewDismissed();
		RefreshNewNotifyItem();
		int devTargetRoleId = RoleDevelopModel.Instance.DevTargetRoleId;
		RoleController.OpenRoleDevelopView((devTargetRoleId > 0) ? devTargetRoleId : RoleViewAgent.GetCurSelectRoleId());
	}
}
