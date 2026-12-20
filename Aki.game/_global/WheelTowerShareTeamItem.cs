using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Util;
using UnrealEngine;

public class WheelTowerShareTeamItem : GridProxyAbstract<TeamChallengeInfo>
{
	private enum EComp
	{
		PnlItem,
		LayoutRole,
		ItemRole,
		TextureSkillIcon,
		SkillEmpty,
		TextScore,
		SprBgNor,
		SprBuffBgRed
	}

	private GenericLayout<WheelTowerRoleItem, RoleDataWithBranch>? RoleIconLayout;

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(1, typeof(UUIHorizontalLayout)),
			(2, typeof(UUIItem)),
			(4, typeof(UUIItem)),
			(3, typeof(UUITexture)),
			(5, typeof(UUIText)),
			(7, typeof(UUISprite))
		};
	}

	protected override void OnStart()
	{
		RoleIconLayout = new GenericLayout<WheelTowerRoleItem, RoleDataWithBranch>((UUILayoutBase)(object)GetHorizontalLayout(1), CreateRoleItem);
	}

	public override void Refresh(TeamChallengeInfo data, bool isSelected, int gridIndex)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int buffId = data.BuffIds[0];
		NewTowerBuff value = WheelTowerConfig.Instance.GetBuffConfigById(buffId).Value;
		string icon = value.Icon;
		SetTextureByPath(icon, GetTexture(3));
		UUISprite? sprite = GetSprite(7);
		if (sprite != null)
		{
			((UUIItem)sprite).SetUIActive(WheelTowerModel.Instance.IsSpecialBuff(buffId));
		}
		LguiUtil.Instance.SetLocalTextNew(GetText(5), "Share_NewTowerTotal_1004", new _003C_003Ez__ReadOnlySingleElementList<object>(data.TeamScore));
		List<RoleDataWithBranch> list = new List<RoleDataWithBranch>();
		foreach (RoleSaveInfo roleSaveInfo in data.RoleSaveInfos)
		{
			list.Add(new RoleDataWithBranch(roleSaveInfo.RoleId, roleSaveInfo.SkillBranchId));
		}
		int teamMaxRoleCount = WheelTowerModel.Instance.GetTeamMaxRoleCount();
		while (list.Count < teamMaxRoleCount)
		{
			list.Add(new RoleDataWithBranch(0, 0));
		}
		RoleIconLayout?.RefreshByData(list);
	}

	private WheelTowerRoleItem CreateRoleItem()
	{
		return new WheelTowerRoleItem
		{
			IsOnlyShowIcon = true,
			CanClick = false
		};
	}
}
