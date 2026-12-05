using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Cysharp.Threading.Tasks;

namespace CSharpScript.Game.Module.InstanceDungeon.Define;

public class InstanceDungeonEntranceFlowFarmGold : InstanceDungeonEntranceFlowBase
{
	private int CurrentFightFormationId;

	protected override void OnCreate()
	{
		AddStep(() =>
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			FarmGoldController.Instance.OpenDefaultFarmGoldView();
		});
		AddStep(() =>
		{
			List<ActivityBaseData> activitiesByType = ActivityModel.Instance.GetActivitiesByType(33);
			if (activitiesByType == null || activitiesByType.Count <= 0)
			{
				RevertStep();
			}
			else
			{
				FarmGoldData activityData = activitiesByType[0] as FarmGoldData;
				UiManager.Instance.OpenView(EUiViewName.MultiTeamRoleSelectView, GetSelectViewData(activityData));
			}
		});
	}

	private MultiTeamRoleSelectData GetSelectViewData(FarmGoldData activityData)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_012b: Unknown result type (might be due to invalid IL or missing references)
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		List<MultiTeamRoleGridData> list = new List<MultiTeamRoleGridData>();
		int instId = InstanceDungeonEntranceModel.Instance.InstanceId;
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instId).Value;
		int fightFormationId = (CurrentFightFormationId = value.FightFormationId);
		FightFormation value2 = FormationConfig.Instance.GetFightFormationConfig(fightFormationId).Value;
		RoleInstance[] array = roleList;
		foreach (RoleInstance roleInstance in array)
		{
			if (roleInstance.GetRoleId() == 0)
			{
				continue;
			}
			bool isHighlight = false;
			foreach (int item4 in value2.RecommendFormationIter())
			{
				if (item4 == roleInstance.GetRoleId())
				{
					isHighlight = true;
					break;
				}
			}
			MultiTeamRoleGridData item = MultiTeamRoleGridData.Phrase(roleInstance, isRecommend: false, isHighlight);
			list.Add(item);
		}
		List<MultiTeamRoleGridData> list2 = new List<MultiTeamRoleGridData>();
		foreach (int item5 in value2.TrialRoleIter())
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(item5);
			RoleModel instance = RoleModel.Instance;
			TrialRoleInfo value3 = trialRoleConfigByGroupId.Value;
			RoleDataBase roleDataById = instance.GetRoleDataById(value3.Id);
			if (roleDataById != null)
			{
				list2.Add(MultiTeamRoleGridData.Phrase(roleDataById, isRecommend: false, isHighlight: false));
			}
		}
		MultiTeamRoleData item2 = MultiTeamRoleData.Phrase("BossRushNormalRole", list);
		List<MultiTeamRoleData> list3 = new List<MultiTeamRoleData>();
		if (list2.Count > 0)
		{
			MultiTeamRoleData item3 = MultiTeamRoleData.Phrase("BossRushTrailRole", list2);
			list3.Add(item3);
		}
		list3.Add(item2);
		var (list4, list5) = activityData.GetBattleSelectRolesAndTags(instId);
		RemoveOutdatedMainRoleTrialIdsAndTags(list4, list5);
		MultiTeamRoleSelectData multiTeamRoleSelectData = MultiTeamRoleSelectData.Phrase(EFilterSortGroupId.EditFormation, 3, list4.ToArray(), () =>
		{
			RevertStep();
			RoleModel.Instance.ClearGamePlayRoleEdit(ESkillBranchCacheType.FarmGold);
		}, (int[] roleIds) =>
		{
			int num = 0;
			for (int j = 0; j < roleIds.Length; j++)
			{
				if (roleIds[j] > 0)
				{
					num++;
				}
			}
			if (num == 0)
			{
				ScrollingTipsController.Instance.ShowTipsByTextId("Text_NoRole_Text");
				return false;
			}
			return true;
		}, (int[] roleIds, int[] tags) =>
		{
			//IL_007e: Unknown result type (might be due to invalid IL or missing references)
			//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
			List<int> list6 = new List<int>(roleIds);
			activityData.SaveLevelBattleSelectRolesAndTags(instId, list6, tags);
			FarmGoldCtx val = FarmGoldCtx.Create();
			for (int j = 0; j < roleIds.Length; j++)
			{
				if (roleIds[j] != 0)
				{
					val.SkillBranchId.Add(tags[j]);
				}
			}
			InstanceDungeonModel.Instance.InstanceEnterContentText.FarmGoldCtx = val;
			int currentSelectEntranceId = FarmGoldData.CurrentSelectEntranceId;
			UniTaskExtensions.ContinueWith<bool>(InstanceDungeonController.Instance.PrewarTeamFightRequest(InstanceDungeonEntranceModel.Instance.InstanceId, list6, currentSelectEntranceId, 0, InstanceDungeonEntranceModel.Instance.TransitionOption, TowerDefenseModel.Instance.GetProtocolPhantomIdList(list6)), (Action<bool>)((bool result) =>
			{
				if (!result)
				{
					RevertStep();
				}
			}));
			RoleModel.Instance.ClearGamePlayRoleEdit(ESkillBranchCacheType.FarmGold);
		}, null, list3, null, "", "Activity_103300004_StartFight");
		BattleTeamModel.Instance.Context.SetInstanceDungeonId(instId);
		MultiTeamTagDataItem multiTeamTagData = MultiTeamTagDataItem.Phrase(list5.ToArray(), ESkillBranchCacheType.FarmGold);
		multiTeamRoleSelectData.SetMultiTeamTagData(multiTeamTagData);
		multiTeamRoleSelectData.RoleViewSource = ERoleViewSource.FarmGold;
		multiTeamRoleSelectData.IfCanSelectCheck = IfCanSelectCheck;
		return multiTeamRoleSelectData;
	}

	private bool IfCanSelectCheck(int roleConfigId, int[] selectedRoleList)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		if (Array.IndexOf(selectedRoleList, roleConfigId) >= 0)
		{
			return true;
		}
		Nullable fightFormationConfig = FormationConfig.Instance.GetFightFormationConfig(CurrentFightFormationId);
		if (!fightFormationConfig.HasValue)
		{
			return false;
		}
		int num = roleConfigId;
		FightFormation value = fightFormationConfig.Value;
		int[] array = value.TrialRole();
		TrialRoleInfo value2;
		foreach (int id in array)
		{
			Nullable trialRoleConfigByGroupId = RoleConfig.Instance.GetTrialRoleConfigByGroupId(id);
			if (trialRoleConfigByGroupId.HasValue)
			{
				value2 = trialRoleConfigByGroupId.Value;
				if (value2.Id == roleConfigId)
				{
					value2 = trialRoleConfigByGroupId.Value;
					num = value2.ParentId;
					break;
				}
			}
		}
		if (num != roleConfigId && Array.IndexOf(selectedRoleList, num) >= 0)
		{
			ScrollingTipsController.Instance.ShowTipsByTextId("BossRushSameFormation");
			return false;
		}
		RoleModel instance = RoleModel.Instance;
		array = selectedRoleList;
		foreach (int num2 in array)
		{
			if (num2 > 0)
			{
				int num3 = num2;
				if (RoleUtils.IsTrialRole(num2))
				{
					value2 = RoleConfig.Instance.GetTrialRoleConfig(num2).Value;
					num3 = value2.ParentId;
				}
				bool flag = instance.IsMainRole(num3) && instance.IsMainRole(num);
				if ((num3 == num) | flag)
				{
					ScrollingTipsController.Instance.ShowTipsByTextId("BossRushSameFormation");
					return false;
				}
			}
		}
		return true;
	}

	public void RemoveOutdatedMainRoleTrialIdsAndTags(List<int> roleList, List<int> tags)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		if (roleList.Count == 0 || tags.Count == 0 || tags.Count != roleList.Count)
		{
			return;
		}
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		RoleModel instance = RoleModel.Instance;
		for (int i = 0; i < roleList.Count; i++)
		{
			int num = roleList[i];
			if (num <= 0)
			{
				continue;
			}
			if (instance.IsMainRole(num) && instance.GetRoleInstanceById(num) == null)
			{
				roleList[i] = 0;
				tags[i] = 0;
			}
			else
			{
				if (!RoleUtils.IsTrialRole(num))
				{
					continue;
				}
				Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(num);
				if (!trialRoleConfig.HasValue)
				{
					continue;
				}
				TrialRoleInfo value = trialRoleConfig.Value;
				int parentId = value.ParentId;
				if (instance.IsMainRole(parentId))
				{
					value = trialRoleConfig.Value;
					if (value.Gender != (int)playerGender)
					{
						roleList[i] = 0;
						tags[i] = 0;
					}
				}
			}
		}
	}
}
