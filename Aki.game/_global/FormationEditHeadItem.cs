using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class FormationEditHeadItem : GridProxyAbstract<int>
{
	private enum EHeadChildType
	{
		SpriteQuality,
		TexRoleIcon,
		SpriteTagIcon,
		PanelRoleHead,
		SpriteEmpty
	}

	protected override void OnRegisterComponent()
	{
		int num = 5;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUISprite));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUISprite));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		num2++;
		span[num2] = (4, typeof(UUIItem));
		ComponentRegisterInfos = list;
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		//IL_0119: Unknown result type (might be due to invalid IL or missing references)
		//IL_011e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = ((roleId > 0) ? RoleConfig.Instance.GetRoleConfig(roleId) : ((Nullable)null));
		UUISprite sprite = GetSprite(0);
		UUITexture texture = GetTexture(1);
		UUISprite sprite2 = GetSprite(2);
		UUIItem? item = GetItem(4);
		if (item != null)
		{
			item.SetUIActive(!val.HasValue);
		}
		UUIItem? item2 = GetItem(3);
		if (item2 != null)
		{
			item2.SetUIActive(val.HasValue);
		}
		if (!val.HasValue)
		{
			((UUIItem)sprite).SetUIActive(false);
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)sprite2).SetUIActive(false);
			return;
		}
		((UUIItem)sprite).SetUIActive(true);
		RoleConfig instance = RoleConfig.Instance;
		RoleInfo value = val.Value;
		Nullable roleQualityInfo = instance.GetRoleQualityInfo(value.QualityId);
		if (roleQualityInfo.HasValue)
		{
			RoleQualityInfo value2 = roleQualityInfo.Value;
			((UUIItem)sprite).SetColor(FColor.FromHex(value2.QualityColor));
		}
		((UUIItem)texture).SetUIActive(true);
		int num = RoleModel.Instance.GetRoleDataById(roleId)?.GetRoleSkinId() ?? 0;
		Nullable val2 = ((num != 0) ? SkinConfig.Instance.GetRoleSkinConfig(num) : ((Nullable)null));
		string roleHeadIcon;
		if (!val2.HasValue)
		{
			value = val.Value;
			roleHeadIcon = value.RoleHeadIcon;
		}
		else
		{
			RoleSkin value3 = val2.Value;
			roleHeadIcon = value3.RoleHeadIcon;
		}
		string path = roleHeadIcon;
		SetTextureByPath(path, texture);
		int roleSkillBranchIndexInCurrentGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInCurrentGamePlay(roleId);
		bool flag = roleSkillBranchIndexInCurrentGamePlay > -1;
		((UUIItem)sprite2).SetUIActive(flag);
		if (flag)
		{
			FRotator val3 = new FRotator(0f, (float)((roleSkillBranchIndexInCurrentGamePlay != 0) ? 180 : 0), 0f);
			((UUIItem)sprite2).SetUIRelativeRotation(ref val3);
		}
	}
}
