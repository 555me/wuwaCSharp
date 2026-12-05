using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerPauseAvatarItem : GridProxyAbstract<int>
{
	private static class EChildType
	{
		public const int TexAvatar = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (1, typeof(UUITexture)) };
	}

	public override void Refresh(int roleId, bool isSelected, int gridIndex)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (texture != null && roleConfig.HasValue)
		{
			((UUIItem)texture).SetUIActive(true);
			RoleInfo value = roleConfig.Value;
			SetRoleIcon(value.RoleHeadIconCircle, texture, roleId);
		}
	}

	public override object GetKey(int roleId, int displayIndex)
	{
		return roleId;
	}
}
