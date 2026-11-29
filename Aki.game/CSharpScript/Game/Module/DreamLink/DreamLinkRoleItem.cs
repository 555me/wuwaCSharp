using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using UnrealEngine;

namespace CSharpScript.Game.Module.DreamLink;

public class DreamLinkRoleItem : UiPanelBase
{
	private class EItemDefine
	{
		public const int ButtonRole = 0;

		public const int TextureRole = 1;

		public const int PanelEmpty = 2;

		public const int PanelRole = 3;
	}

	public int Index;

	protected int InstId;

	public Action? RefreshHandle;

	protected DreamLinkData ActivityBaseData;

	protected int RoleId => ActivityBaseData.GetBossRoleId(InstId, Index);

	public DreamLinkRoleItem(DreamLinkData activityBaseData)
	{
		ActivityBaseData = activityBaseData;
	}

	protected override void OnRegisterComponent()
	{
		int num = 4;
		List<(int, Type)> list = new List<(int, Type)>(num);
		CollectionsMarshal.SetCount(list, num);
		Span<(int, Type)> span = CollectionsMarshal.AsSpan(list);
		int num2 = 0;
		span[num2] = (0, typeof(UUIButtonComponent));
		num2++;
		span[num2] = (1, typeof(UUITexture));
		num2++;
		span[num2] = (2, typeof(UUIItem));
		num2++;
		span[num2] = (3, typeof(UUIItem));
		ComponentRegisterInfos = list;
		num2 = 1;
		List<(int, Delegate)> list2 = new List<(int, Delegate)>(num2);
		CollectionsMarshal.SetCount(list2, num2);
		Span<(int, Delegate)> span2 = CollectionsMarshal.AsSpan(list2);
		num = 0;
		span2[num] = (0, new Action(OnClickRole));
		BtnBindInfo = list2;
	}

	private void OnClickRole()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(InstId);
		if (!config.HasValue)
		{
			return;
		}
		FormationConfig instance = FormationConfig.Instance;
		InstanceDungeon value = config.Value;
		Nullable fightFormationConfig = instance.GetFightFormationConfig(value.FightFormationId);
		if (!fightFormationConfig.HasValue)
		{
			return;
		}
		List<RoleDataBase> list = new List<RoleDataBase>();
		IReadOnlyList<BattleLinkCharacter> readOnlyList = DreamLinkConfig.Instance.GetRoleConfigList() ?? Array.Empty<BattleLinkCharacter>();
		FightFormation value2 = fightFormationConfig.Value;
		int[] array = value2.TrialRole();
		foreach (int id in array)
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(id);
			RoleModel instance2 = RoleModel.Instance;
			TrialRoleInfo value3 = trialRoleConfigByGroupId.Value;
			RoleDataBase roleDataById = instance2.GetRoleDataById(value3.Id);
			if (roleDataById != null)
			{
				list.Add(roleDataById);
			}
		}
		bool flag = false;
		foreach (BattleLinkCharacter item in readOnlyList)
		{
			BattleLinkCharacter current = item;
			if (!current.IsShowInTeamView)
			{
				continue;
			}
			RoleInstance roleInstanceById = RoleModel.Instance.GetRoleInstanceById(current.Id);
			if (roleInstanceById != null && !(RoleModel.Instance.IsMainRole(current.Id) & flag))
			{
				if (RoleModel.Instance.IsMainRole(current.Id))
				{
					flag = true;
				}
				list.Add(roleInstanceById);
			}
		}
		list.Sort((RoleDataBase a, RoleDataBase b) => a.IsTrialRole() ? 1 : (-1));
		TeamRoleSelectViewData teamRoleSelectViewData = new TeamRoleSelectViewData(EFilterSortGroupId.EditFormation, RoleId, list, (int roleId) =>
		{
			if (RoleId == roleId)
			{
				ActivityBaseData.SetBossRoleId(InstId, Index, 0);
			}
			else
			{
				int roleId2 = RoleId;
				List<int> allBossRoleId = ActivityBaseData.GetAllBossRoleId(InstId);
				for (int j = 0; j < allBossRoleId.Count; j++)
				{
					if (allBossRoleId[j] == roleId)
					{
						ActivityBaseData.SetBossRoleId(InstId, j, roleId2);
						break;
					}
				}
				ActivityBaseData.SetBossRoleId(InstId, Index, roleId);
			}
			RefreshHandle?.Invoke();
		}, null, Index + 1);
		teamRoleSelectViewData.FormationRoleList = ActivityBaseData.GetAllBossRoleId(InstId).ToArray();
		teamRoleSelectViewData.IsNeedRevive = IsNeedRevive;
		teamRoleSelectViewData.GetConfirmButtonTextCallBack = GetConfirmButtonTextFunction;
		teamRoleSelectViewData.GetConfirmButtonEnableCallBack = CanJoinTeam;
		teamRoleSelectViewData.CanJoinTeam = CanJoinTeam;
		teamRoleSelectViewData.BackCallBack = OnSelectBack;
		RoleController.Instance.OpenTeamRoleSelectView(teamRoleSelectViewData);
	}

	private void OnSelectBack()
	{
		List<int> allBossRoleId = ActivityBaseData.GetAllBossRoleId(InstId);
		for (int i = 0; i < allBossRoleId.Count; i++)
		{
			RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(allBossRoleId[i]);
			if ((roleDataById == null || !roleDataById.IsTrialRole()) && RoleModel.Instance.GetRoleInstanceById(allBossRoleId[i]) == null)
			{
				ActivityBaseData.SetBossRoleId(InstId, i, 0);
				RefreshHandle?.Invoke();
			}
		}
	}

	private bool IsNeedRevive(int roleConfigId)
	{
		if (RoleModel.Instance.GetRoleDataById(roleConfigId)?.IsTrialRole() != true && FormationModel.Instance.IsRoleDead(roleConfigId))
		{
			return true;
		}
		return false;
	}

	private bool CanJoinTeam(int roleId)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_00eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		if (roleId == RoleId)
		{
			return true;
		}
		IReadOnlyList<BattleLinkCharacter> readOnlyList = DreamLinkConfig.Instance.GetRoleConfigList() ?? Array.Empty<BattleLinkCharacter>();
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (FormationModel.Instance.IsRoleDead(roleId) && (roleDataById == null || !roleDataById.IsTrialRole()))
		{
			return false;
		}
		bool flag = false;
		foreach (BattleLinkCharacter item in readOnlyList)
		{
			BattleLinkCharacter current = item;
			if (current.Id == roleId && current.IsShowInTeamView)
			{
				flag = true;
				break;
			}
		}
		if (!flag && (roleDataById == null || !roleDataById.IsTrialRole()))
		{
			return false;
		}
		for (int i = 0; i < 3; i++)
		{
			int num = ActivityBaseData.GetAllBossRoleId(InstId)[i];
			RoleDataBase roleDataById2 = RoleModel.Instance.GetRoleDataById(num);
			TrialRoleInfo value;
			if (roleDataById2 != null && roleDataById2.IsTrialRole())
			{
				Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(num);
				if (trialRoleConfig.HasValue)
				{
					value = trialRoleConfig.Value;
					if (value.ParentId == roleId)
					{
						return false;
					}
				}
			}
			if (roleDataById == null || !roleDataById.IsTrialRole())
			{
				continue;
			}
			Nullable trialRoleConfig2 = RoleConfig.Instance.GetTrialRoleConfig(roleId);
			if (trialRoleConfig2.HasValue)
			{
				value = trialRoleConfig2.Value;
				if (num == value.ParentId)
				{
					return false;
				}
			}
		}
		return true;
	}

	private string? GetConfirmButtonTextFunction(int roleConfigId)
	{
		if (roleConfigId == 0)
		{
			return null;
		}
		if (RoleId == 0)
		{
			return "JoinText";
		}
		if (RoleId == roleConfigId)
		{
			return "GoDownText";
		}
		return "ChangeText";
	}

	public void RefreshInstId(int instId)
	{
		InstId = instId;
		Refresh();
	}

	public void Refresh()
	{
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		int roleId = RoleId;
		bool flag = roleId == 0;
		((UUIItem)GetTexture(1)).SetUIActive(!flag);
		GetItem(3).SetUIActive(!flag);
		GetItem(2).SetUIActive(flag);
		if (flag)
		{
			return;
		}
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		if (roleDataById == null)
		{
			return;
		}
		RoleInfo value2;
		if (roleDataById.IsTrialRole())
		{
			Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(roleId);
			if (trialRoleConfig.HasValue)
			{
				RoleConfig instance = RoleConfig.Instance;
				TrialRoleInfo value = trialRoleConfig.Value;
				Nullable roleConfig = instance.GetRoleConfig(value.ParentId);
				if (roleConfig.HasValue)
				{
					value2 = roleConfig.Value;
					SetTextureByPath(value2.RoleHeadIcon, GetTexture(1));
				}
			}
		}
		else
		{
			Nullable roleConfig2 = RoleConfig.Instance.GetRoleConfig(roleId);
			if (roleConfig2.HasValue)
			{
				value2 = roleConfig2.Value;
				SetTextureByPath(value2.RoleHeadIcon, GetTexture(1));
			}
		}
	}
}
