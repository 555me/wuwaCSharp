using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeRoleSelectItem : UiPanelBase
{
	private class EComponents
	{
		public const int BtnRole = 0;

		public const int PanelRole = 1;

		public const int TexRole = 2;

		public const int PanelEmpty = 3;

		public const int PanelNewUnlock = 4;
	}

	public Action<int>? OnClickRoleCallback;

	public int Index;

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		num2++;
		span[num2] = (2, typeof(UUITexture));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRole));
		BtnBindInfo = list2;
	}

	private void OnClickRole()
	{
		OnClickRoleCallback?.Invoke(Index);
	}

	public void Refresh(int roleId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		bool flag = roleId == 0;
		((UUIItem)GetTexture(2)).SetUIActive(!flag);
		GetItem(1).SetUIActive(!flag);
		GetItem(3).SetUIActive(flag);
		if (!flag)
		{
			RoleDataBase roleDataBase = RoleModel.Instance?.GetRoleDataById(roleId);
			if (roleDataBase != null)
			{
				RoleInfo roleConfig = roleDataBase.GetRoleConfig();
				string roleHeadIconCircle = roleConfig.RoleHeadIconCircle;
				int roleSkinId = roleDataBase.GetRoleSkinId();
				SetRoleSkinIcon(roleHeadIconCircle, GetTexture(2), roleSkinId);
			}
		}
	}

	public void ShowNewUnlockRole(bool isShow)
	{
		GetItem(4).SetUIActive(isShow);
	}
}
