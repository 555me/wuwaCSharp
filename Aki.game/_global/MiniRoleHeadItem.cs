using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class MiniRoleHeadItem : UiPanelBase
{
	private enum EChildType
	{
		RoleHeadTexture
	}

	private readonly int RoleConfigId;

	public MiniRoleHeadItem(UUIItem parentUiItem, int roleConfigId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		CreateThenShowByResourceIdAsync("UiItem_MiniRoleHead_Prefab", parentUiItem);
		RoleConfigId = roleConfigId;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	protected override void OnStart()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(0);
		if (texture == null)
		{
			return;
		}
		Nullable config = ConfigRoleInfoById.GetConfig(RoleConfigId, true);
		if (config.HasValue)
		{
			RoleInfo value = config.Value;
			string roleHeadIconBig = value.RoleHeadIconBig;
			if (!string.IsNullOrEmpty(roleHeadIconBig))
			{
				SetRoleIcon(roleHeadIconBig, texture, RoleConfigId);
			}
		}
	}
}
