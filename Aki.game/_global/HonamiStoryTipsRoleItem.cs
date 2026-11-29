using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class HonamiStoryTipsRoleItem : UiPanelBase
{
	private enum ERole
	{
		Icon,
		Sprite,
		SpriteBg
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite)),
			(2, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		UUIItem? rootItem = RootItem;
		if (rootItem != null)
		{
			rootItem.SetPivot(new FVector2D(0f, 0f));
		}
	}

	public void Refresh(int id)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(id);
		RoleInfo value = roleConfig.Value;
		SetRoleIcon(value.RoleHeadIconCircle, GetTexture(0), id);
	}
}
