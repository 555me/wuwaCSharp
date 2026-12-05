using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class TowerCurrentTeamRoleItem : GridProxyAbstract<int>
{
	private enum EChildType
	{
		RoleItem,
		RoleTexture,
		TagSprite
	}

	protected override void OnRegisterComponent()
	{
		int num = 3;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIItem));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		//IL_0105: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		UUITexture roleTexture = GetTexture(1);
		if (roleId == 0)
		{
			((UUIItem)roleTexture).SetUIActive(false);
			UUISprite? sprite = GetSprite(2);
			if (sprite != null)
			{
				((UUIItem)sprite).SetUIActive(false);
			}
			return;
		}
		((UUIItem)roleTexture).SetUIActive(false);
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		RoleInfo value = ((roleDataById != null) ? new Nullable(roleDataById.GetRoleConfig()) : RoleConfig.Instance.GetRoleConfig(roleId)).Value;
		string roleHeadIconCircle = value.RoleHeadIconCircle;
		int skinId = roleDataById?.GetRoleSkinId() ?? value.SkinId;
		SetRoleSkinIcon(roleHeadIconCircle, roleTexture, skinId, null, (bool _) =>
		{
			((UUIItem)roleTexture).SetUIActive(true);
		});
		int roleSkillBranchIdInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIdInCurrentGamePlay(roleId);
		UUISprite sprite2 = GetSprite(2);
		if (sprite2 != null)
		{
			((UUIItem)sprite2).SetUIActive(roleSkillBranchIdInCurrentGamePlay > 0);
		}
		if (roleSkillBranchIdInCurrentGamePlay > 0)
		{
			int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(roleId);
			FVector val = new FVector(0f, (float)(roleSkillBranchIndexInCurrentGamePlay * 180), 0f);
			FRotator val2 = FRotator.MakeFromEuler(ref val);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIRelativeRotation(ref val2);
			}
		}
	}
}
