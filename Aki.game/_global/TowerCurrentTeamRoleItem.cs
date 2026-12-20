using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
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
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_013f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0144: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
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
		int num = roleDataById?.GetRoleSkinId() ?? value.SkinId;
		Nullable val = ((num > 0) ? SkinConfig.Instance.GetRoleSkinConfig(num) : ((Nullable)null));
		object obj;
		if (!val.HasValue)
		{
			obj = null;
		}
		else
		{
			RoleSkin valueOrDefault = val.GetValueOrDefault();
			obj = valueOrDefault.RoleHeadIconCircle;
		}
		if (obj == null)
		{
			obj = value.RoleHeadIconCircle;
		}
		string path = (string)obj;
		SetRoleSkinIcon(path, roleTexture, num, null, (bool _) =>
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
			FVector val2 = new FVector(0f, (float)(roleSkillBranchIndexInCurrentGamePlay * 180), 0f);
			FRotator val3 = FRotator.MakeFromEuler(ref val2);
			if (sprite2 != null)
			{
				((UUIItem)sprite2).SetUIRelativeRotation(ref val3);
			}
		}
	}
}
