using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class RogueTaskRoleItem : UiPanelBase
{
	protected int RoleId;

	protected bool IsLock = true;

	public LevelSequencePlayer? LevelSequencePlayer;

	public RogueTaskRoleItem(int roleId, bool bIsLock)
	{
		RoleId = roleId;
		IsLock = bIsLock;
	}

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUITexture)),
			(1, typeof(UUIItem))
		};
	}

	protected override void OnStart()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		LevelSequencePlayer = new LevelSequencePlayer(RootItem);
		UUIItem? item = GetItem(1);
		if (item != null)
		{
			item.SetUIActive(IsLock);
		}
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(RoleId);
		RoleInfo value = roleConfig.Value;
		SetTextureByPath(value.FormationRoleCard, GetTexture(0));
	}

	protected override void OnBeforeDestroy()
	{
		LevelSequencePlayer = null;
	}

	public void SetCharUnlock()
	{
		if (IsLock)
		{
			IsLock = false;
			LevelSequencePlayer?.PlayLevelSequenceByName("Unlock");
		}
	}
}
