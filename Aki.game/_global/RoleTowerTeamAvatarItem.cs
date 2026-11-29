using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class RoleTowerTeamAvatarItem : GridProxyAbstract<RoleTowerTeamAvatarData>
{
	private static class EChildType
	{
		public const int TexRoleHead = 1;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (1, typeof(UUITexture)) };
	}

	public override void Refresh(RoleTowerTeamAvatarData data, bool isSelected, int gridIndex)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(1);
		if (texture != null)
		{
			Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(data.RoleId);
			if (!roleConfig.HasValue)
			{
				((UUIItem)texture).SetUIActive(false);
				return;
			}
			((UUIItem)texture).SetUIActive(true);
			RoleInfo value = roleConfig.Value;
			SetRoleIcon(value.RoleHeadIconCircle, texture, data.RoleId);
		}
	}
}
