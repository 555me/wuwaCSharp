using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

internal class TeamRoleItem : GridProxyAbstract<TeamData>
{
	private class ETeamRoleComponent
	{
		public const int Button = 0;

		public const int BgSprite = 1;

		public const int RoleTexture = 2;
	}

	private TeamData CurrentTeamData = new TeamData();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIButtonComponent)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture))
		};
	}

	public override void Refresh(TeamData data, bool isSelected, int gridIndex)
	{
		CurrentTeamData = data;
		RefreshRoleTexture();
	}

	private void RefreshRoleTexture()
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentTeamData.RoleId == 0)
		{
			((UUIItem)GetTexture(2)).SetUIActive(false);
			return;
		}
		((UUIItem)GetTexture(2)).SetUIActive(true);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(CurrentTeamData.RoleId);
		RoleInfo value = roleConfig.Value;
		SetRoleIcon(value.RoleHeadIconCircle, GetTexture(2), CurrentTeamData.RoleId);
	}
}
