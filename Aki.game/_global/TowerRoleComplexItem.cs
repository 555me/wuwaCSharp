using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TowerRoleComplexItem : UiPanelBase
{
	private enum EChildType
	{
		BgQualitySprite,
		RoleIcon,
		RoleLevelItem,
		RoleLevelText,
		BgRoleLevelText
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
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIText));
		num2++;
		span[num2] = (4, typeof(UUISprite));
		ComponentRegisterInfos = list;
	}

	protected override void OnStart()
	{
		GetItem(2).SetUIActive(true);
		((UUIItem)GetText(3)).SetUIActive(false);
		((UUIItem)GetSprite(4)).SetUIActive(false);
	}

	public void RefreshRoleId(int roleId)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		UUISprite sprite = GetSprite(0);
		if (roleId == 0)
		{
			((UUIItem)texture).SetUIActive(false);
			((UUIItem)sprite).SetUIActive(false);
			return;
		}
		((UUIItem)texture).SetUIActive(true);
		((UUIItem)sprite).SetUIActive(true);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		int num = RoleModel.Instance.GetRoleDataById(roleId)?.GetRoleSkinId() ?? 0;
		Nullable val = ((num > 0) ? SkinConfig.Instance.GetRoleSkinConfig(num) : ((Nullable)null));
		RoleInfo value2;
		if (val.HasValue)
		{
			RoleSkin value = val.Value;
			SetRoleIconByRoleIdOrSkinId(value.RoleHeadIconBig, texture, roleId, num);
		}
		else
		{
			value2 = roleConfig.Value;
			SetRoleIcon(value2.RoleHeadIconBig, texture, roleId);
		}
		RoleConfig instance = RoleConfig.Instance;
		value2 = roleConfig.Value;
		Nullable roleQualityInfo = instance.GetRoleQualityInfo(value2.QualityId);
		RoleQualityInfo value3 = roleQualityInfo.Value;
		SetSpriteByPath(value3.Image, sprite, setSize: false);
	}
}
