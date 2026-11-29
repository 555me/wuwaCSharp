using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Util;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.BossRush;

internal class BossRushTeamRoleItem : GridProxyAbstract<BossRushTeamData>
{
	private BossRushTeamData CurrentTeamData = new BossRushTeamData();

	protected override void OnRegisterComponent()
	{
		ComponentRegisterInfos = new List<(int, Type)>
		{
			(0, typeof(UUIItem)),
			(1, typeof(UUISprite)),
			(2, typeof(UUITexture))
		};
	}

	protected void OnClickButton()
	{
		if (!UiManager.Instance.IsViewShow(EUiViewName.TeamRoleSelectView))
		{
			UiManager.Instance.OpenView(EUiViewName.TeamRoleSelectView, GetRoleSelectViewData());
		}
	}

	private TeamRoleSelectViewData GetRoleSelectViewData()
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		//IL_023c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0241: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentTeamData.TeamInfo == null || CurrentTeamData.TeamInfo.LevelInfo == null)
		{
			return new TeamRoleSelectViewData(EFilterSortGroupId.EditFormation, 0, new List<RoleDataBase>(), null, null);
		}
		InstanceDungeon value = CurrentTeamData.TeamInfo.LevelInfo.GetInstanceDungeonConfig().Value;
		int fightFormationId = value.FightFormationId;
		Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
		List<RoleDataBase> list = new List<RoleDataBase>();
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance roleInstance in roleList)
		{
			if (roleInstance.GetRoleId() != 0)
			{
				list.Add(roleInstance);
			}
		}
		int[] array;
		if (fightFormationConfig.HasValue)
		{
			FightFormation value2 = fightFormationConfig.Value;
			array = value2.TrialRole();
			foreach (int id in array)
			{
				Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(id);
				if (trialRoleConfigByGroupId.HasValue)
				{
					RoleModel instance = RoleModel.Instance;
					TrialRoleInfo value3 = trialRoleConfigByGroupId.Value;
					RoleDataBase roleDataById = instance.GetRoleDataById(value3.Id);
					if (roleDataById != null)
					{
						list.Add(roleDataById);
					}
				}
			}
		}
		int currentRoleId = ((CurrentTeamData.TeamInfo.GetCurrentTeamMembers().Length > GridIndex) ? CurrentTeamData.TeamInfo.GetCurrentTeamMembers()[GridIndex] : 0);
		TeamRoleSelectViewData teamRoleSelectViewData = new TeamRoleSelectViewData(EFilterSortGroupId.EditFormation, currentRoleId, list, OnEnsureFormation, null, GridIndex + 1);
		teamRoleSelectViewData.CanConfirmFunc = CanConfirmFunc;
		teamRoleSelectViewData.CanJoinTeam = CanJoinTeam;
		teamRoleSelectViewData.SetGetConfirmButtonTextFunction(GetConfirmButtonTextFunction);
		int[] currentTeamMembers = CurrentTeamData.TeamInfo.GetCurrentTeamMembers();
		List<int> list2 = new List<int>();
		array = currentTeamMembers;
		foreach (int num in array)
		{
			if (num != 0)
			{
				list2.Add(num);
			}
		}
		teamRoleSelectViewData.FormationRoleList = list2.ToArray();
		BattleTeamDungeonContext context = BattleTeamModel.Instance.Context;
		BossRushLevelDetailInfo? levelInfo = CurrentTeamData.TeamInfo.LevelInfo;
		int value4;
		if (levelInfo == null)
		{
			value4 = 0;
		}
		else
		{
			value = levelInfo.GetInstanceDungeonConfig().Value;
			value4 = value.Id;
		}
		context.SetInstanceDungeonId(value4);
		return teamRoleSelectViewData;
	}

	private string? GetConfirmButtonTextFunction(int roleConfigId)
	{
		if (roleConfigId == 0)
		{
			return null;
		}
		if (CurrentTeamData.TeamInfo == null)
		{
			return null;
		}
		int[] currentTeamMembers = CurrentTeamData.TeamInfo.GetCurrentTeamMembers();
		int num = ((GridIndex < currentTeamMembers.Length) ? currentTeamMembers[GridIndex] : 0);
		int num2 = Array.IndexOf(currentTeamMembers, roleConfigId);
		if (num == 0 && num2 == -1)
		{
			return "JoinText";
		}
		if (num == roleConfigId)
		{
			return "GoDownText";
		}
		return "ChangeText";
	}

	private bool CanJoinTeam(int roleId)
	{
		if (CurrentTeamData.TeamInfo == null)
		{
			return false;
		}
		return Array.IndexOf(CurrentTeamData.TeamInfo.GetCurrentTeamMembers(), roleId) == -1;
	}

	private bool CanConfirmFunc(int roleId)
	{
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_015c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0161: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentTeamData.TeamInfo == null || CurrentTeamData.TeamInfo.LevelInfo == null)
		{
			return false;
		}
		int[] currentTeamMembers = CurrentTeamData.TeamInfo.GetCurrentTeamMembers();
		if (((GridIndex < currentTeamMembers.Length) ? currentTeamMembers[GridIndex] : 0) == roleId)
		{
			return true;
		}
		int num = Array.IndexOf(currentTeamMembers, roleId);
		if (num != -1 && num != GridIndex)
		{
			return true;
		}
		InstanceDungeon value = CurrentTeamData.TeamInfo.LevelInfo.GetInstanceDungeonConfig().Value;
		int fightFormationId = value.FightFormationId;
		Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(fightFormationId);
		if (!fightFormationConfig.HasValue)
		{
			return true;
		}
		int num2 = roleId;
		bool result = true;
		FightFormation value2 = fightFormationConfig.Value;
		int[] array = value2.TrialRole();
		TrialRoleInfo value3;
		foreach (int id in array)
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(id);
			if (trialRoleConfigByGroupId.HasValue)
			{
				value3 = trialRoleConfigByGroupId.Value;
				if (value3.Id == roleId)
				{
					value3 = trialRoleConfigByGroupId.Value;
					num2 = value3.ParentId;
					break;
				}
			}
		}
		int[] currentTeamMembers2 = CurrentTeamData.TeamInfo.GetCurrentTeamMembers();
		for (int j = 0; j < currentTeamMembers2.Length; j++)
		{
			int num3 = currentTeamMembers2[j];
			if (num3 != 0 && j != GridIndex)
			{
				int num4 = num3;
				Nullable trialRoleConfigByGroupId2 = RoleConfig.Instance.GetTrialRoleConfigByGroupId(num3);
				if (trialRoleConfigByGroupId2.HasValue)
				{
					value3 = trialRoleConfigByGroupId2.Value;
					num4 = value3.ParentId;
				}
				if (num4 == num2)
				{
					result = false;
					ScrollingTipsController.Instance.ShowTipsByTextId("BossRushSameFormation");
					break;
				}
			}
		}
		return result;
	}

	private void OnEnsureFormation(int roleId)
	{
		if (CurrentTeamData.TeamInfo == null)
		{
			return;
		}
		int[] currentTeamMembers = CurrentTeamData.TeamInfo.GetCurrentTeamMembers();
		int num = ((GridIndex < currentTeamMembers.Length) ? currentTeamMembers[GridIndex] : 0);
		int num2 = Array.IndexOf(currentTeamMembers, roleId);
		if (num == 0 && num2 == -1)
		{
			CurrentTeamData.TeamInfo.SetIndexTeamMembers(GridIndex, roleId);
		}
		else if (num == roleId)
		{
			CurrentTeamData.TeamInfo.SetIndexTeamMembers(GridIndex, 0);
		}
		else
		{
			if (num2 != -1)
			{
				CurrentTeamData.TeamInfo.SetIndexTeamMembers(num2, num);
			}
			CurrentTeamData.TeamInfo.SetIndexTeamMembers(GridIndex, roleId);
		}
		CurrentTeamData.TeamInfo.ReSortTeamMembers();
		CurrentTeamData.OnSelectRole?.Invoke();
	}

	public override void Refresh(BossRushTeamData data, bool isSelected, int gridIndex)
	{
		CurrentTeamData = data;
		RefreshRoleTexture();
	}

	private void RefreshRoleTexture()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentTeamData.RoleId == 0)
		{
			((UUIItem)GetTexture(2)).SetUIActive(false);
			return;
		}
		((UUIItem)GetTexture(2)).SetUIActive(true);
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(CurrentTeamData.RoleId);
		if (roleConfig.HasValue)
		{
			RoleInfo value = roleConfig.Value;
			SetRoleIcon(value.RoleHeadIconCircle, GetTexture(2), CurrentTeamData.RoleId);
		}
	}
}
