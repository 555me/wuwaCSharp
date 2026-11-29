using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class RoleHeadGrid : UiPanelBase
{
	private enum EChildType
	{
		RoleHeadTexture
	}

	private int RoleId;

	private Nullable Config
	{
		get
		{
			if (RoleId == 0)
			{
				return null;
			}
			return RoleConfig.Instance.GetRoleConfig(RoleId);
		}
	}

	public RoleHeadGrid(AActor actor)
	{
		CreateThenShowByActor(actor);
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)> { (0, typeof(UUITexture)) };
	}

	private void UpdateHeadTexture()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = Config;
		if (!config.HasValue)
		{
			return;
		}
		UUITexture texture = GetTexture(0);
		if (texture != null)
		{
			RoleInfo value = config.Value;
			string roleHeadIconBig = value.RoleHeadIconBig;
			if (!string.IsNullOrEmpty(roleHeadIconBig))
			{
				SetRoleIcon(roleHeadIconBig, texture, RoleId);
			}
		}
	}

	public void Refresh(int roleId)
	{
		RoleId = roleId;
		UpdateHeadTexture();
	}
}
