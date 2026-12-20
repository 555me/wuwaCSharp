using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerRoleSimpleItem : GridProxyAbstract<RoleDataWithBranch>
{
	private enum EChildType
	{
		RoleIcon,
		ItemSkillTag
	}

	protected override void OnRegisterComponent()
	{
		int num = 2;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUITexture));
		num2++;
		span[num2] = (1, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(RoleDataWithBranch data, bool isSelected, int gridIndex)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		if (data.RoleId == 0)
		{
			GetItem(1).SetUIActive(false);
			((UUIItem)GetTexture(0)).SetUIActive(false);
			return;
		}
		((UUIItem)GetTexture(0)).SetUIActive(true);
		RefreshRoleIcon(data.RoleId);
		UUIItem item = GetItem(1);
		bool flag = data.SkillBranchId > 0;
		item.SetUIActive(flag);
		if (flag)
		{
			int roleBranchIndexById = RoleModel.Instance.GetRoleBranchIndexById(data.RoleId, data.SkillBranchId);
			FVector val = new FVector(0f, (float)(roleBranchIndexById * 180), 0f);
			FRotator val2 = FRotator.MakeFromEuler(ref val);
			item.SetUIRelativeRotation(ref val2);
		}
	}

	private void RefreshRoleIcon(int roleId)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(0);
		int num = RoleModel.Instance.GetRoleDataById(roleId)?.GetRoleSkinId() ?? 0;
		Nullable val = ((num > 0) ? SkinConfig.Instance.GetRoleSkinConfig(num) : ((Nullable)null));
		if (val.HasValue)
		{
			RoleSkin value = val.Value;
			SetRoleIconByRoleIdOrSkinId(value.RoleHeadIcon, texture, roleId, num);
		}
		else
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
			RoleInfo value2 = roleConfig.Value;
			SetRoleIcon(value2.RoleHeadIcon, texture, roleId);
		}
	}
}
