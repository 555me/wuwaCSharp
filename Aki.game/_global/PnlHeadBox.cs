using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class PnlHeadBox : UiPanelBase
{
	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		ComponentRegisterInfos = list;
	}

	public void RefreshView(int roleId)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		((UUIItem)GetSprite(0)).SetUIActive(roleId == 0);
		((UUIItem)GetTexture(1)).SetUIActive(roleId != 0);
		if (roleId == 0)
		{
			return;
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (roleConfig.HasValue)
		{
			RoleSkinData roleSkinDataByRoleId = RoleSkinModel.Instance.GetRoleSkinDataByRoleId(roleId);
			RoleInfo value;
			string roleHeadIconLarge;
			if (roleSkinDataByRoleId == null)
			{
				value = roleConfig.Value;
				roleHeadIconLarge = value.RoleHeadIconLarge;
			}
			else
			{
				RoleSkin roleSkinConfig = roleSkinDataByRoleId.GetRoleSkinConfig();
				roleHeadIconLarge = roleSkinConfig.RoleHeadIconLarge;
			}
			string path = roleHeadIconLarge;
			UUITexture? texture = GetTexture(1);
			value = roleConfig.Value;
			SetRoleIconByRoleIdOrSkinId(path, texture, roleId, value.SkinId);
		}
	}
}
