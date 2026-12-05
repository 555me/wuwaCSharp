using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

public class TeamPlayerSelectionComponent : UiPanelBase
{
	private int? RoleId;

	private int? TeamNumber;

	public bool IsSet;

	public TeamPlayerSelectionComponent(UUIItem parent)
	{
		CreateThenShowByActor(((UActorComponent)parent).GetOwner());
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUISprite))
		};
	}

	protected override void OnBeforeDestroy()
	{
		RoleId = null;
		TeamNumber = null;
		IsSet = false;
	}

	public void SetRoleId(int roleId)
	{
		RoleId = roleId;
	}

	public void SetTeamNumber(int teamNumber)
	{
		TeamNumber = teamNumber;
	}

	public void RefreshItem()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		UUITexture texture = GetTexture(0);
		RoleInfo value = RoleConfig.Instance.GetRoleConfig(RoleId.Value).Value;
		string roleHeadIconBig = value.RoleHeadIconBig;
		SetTextureByPath(roleHeadIconBig, texture);
		UUISprite sprite = GetSprite(1);
		string resourcePath = UiResourceConfig.Instance.GetResourcePath($"SP_Online{TeamNumber}PIcon");
		SetSpriteByPath(resourcePath, sprite, setSize: false);
		IsSet = true;
	}
}
