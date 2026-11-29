using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Cook.View;

public class OpenCookRoleButton : UiPanelBase
{
	private Action? OnCallback;

	public OpenCookRoleButton(UUIItem uiItem)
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
		span2[num] = (0, (Action)(() =>
		{
			OpenCookRole();
		}));
		BtnBindInfo = list2;
	}

	public void RefreshIcon(int roleId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		RoleInfo roleConfig = roleDataById.GetRoleConfig();
		SetRoleIcon(roleConfig.RoleHeadIcon, GetTexture(1), roleId);
	}

	public void RefreshRedDot(int roleId, int itemId)
	{
		GetItem(2).SetUIActive(CookController.Instance.CheckIsBuffEx(roleId, itemId));
	}

	public void BindOnCallback(Action onCallback)
	{
		OnCallback = onCallback;
	}

	private void OpenCookRole()
	{
		if (OnCallback != null)
		{
			OnCallback();
		}
	}
}
