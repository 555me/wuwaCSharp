using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Manufacture.Common;

public class OpenHelpRoleButton : UiPanelBase
{
	private class EOpenHelpRoleDefine
	{
		public const int OpenButton = 0;

		public const int RoleIconTexture = 1;

		public const int RedDotItem = 2;
	}

	private Action? OnCallback;

	public OpenHelpRoleButton(UUIItem uiItem)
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
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OpenHelpRole));
		BtnBindInfo = list2;
	}

	public void RefreshIcon()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		int? currentRoleId = CommonManager.Instance.GetCurrentRoleId();
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(currentRoleId.Value);
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		SetRoleIcon(roleConfig.RoleHeadIcon, GetTexture(1), currentRoleId.Value);
	}

	public void RefreshRedDot(int itemId)
	{
		int? currentRoleId = CommonManager.Instance.GetCurrentRoleId();
		GetItem(2).SetUIActive(CommonManager.Instance.CheckIsBuffEx(currentRoleId.Value, itemId));
	}

	public void BindOnCallback(Action onCallback)
	{
		OnCallback = onCallback;
	}

	private void OpenHelpRole()
	{
		if (OnCallback != null)
		{
			OnCallback();
		}
	}
}
