using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Common.MediumItemGrid;
using UnrealEngine;

public class BabelTowerRoleListItem : SyncGridProxyAbstract<BabelTowerRoleListItemData>
{
	private const int MAX_SELECT_ROLE_COUNT = 3;

	public BabelTowerRoleListItemData Data;

	private readonly MediumItemGrid RoleGrid = new MediumItemGrid();

	protected override void OnStart()
	{
		RoleGrid.Initialize((AActor?)(object)RootActor);
		RoleGrid.SetToggleInteractive(state: true);
		RoleGrid.BindOnCanExecuteChange(OnCanGridToggleStateChange);
		RoleGrid.BindOnExtendToggleStateChanged(OnGridToggleStateChanged);
		RoleGrid.SetUseFixedAsync(bUseFixedAsync: true);
	}

	private bool OnCanGridToggleStateChange(object? data, bool isForceSelected, EToggleState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if ((int)state != 0)
		{
			return true;
		}
		BabelTowerRoleSelectPanel ownerPanel = Data.OwnerPanel;
		if (ownerPanel == null)
		{
			return true;
		}
		int configId = Data.RoleData.GetDataId();
		int roleId = Data.RoleData.GetRoleId();
		HashSet<int> selectedSet = RoleSelectModel.Instance.SelectedRoleSet;
		if (selectedSet.Count >= 3 && !selectedSet.Contains(configId))
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamRoleFull");
			ownerPanel.OnMaxSelectReached?.Invoke();
			return false;
		}
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		List<RoleDataBase> trialRoleList = ownerPanel.GetTrialRoleList();
		if (NoLinq.Any<RoleInstance>((IEnumerable<RoleInstance>)roleList, (Func<RoleInstance, bool>)IsSameSelectedRole) || NoLinq.Any<RoleDataBase>((IEnumerable<RoleDataBase>)trialRoleList, (Func<RoleDataBase, bool>)IsSameSelectedRole))
		{
			ScrollingTipsController.Instance.ShowTipsById("EditBattleTeamSameRole");
			return false;
		}
		return true;
		bool IsSameSelectedRole(RoleDataBase role)
		{
			if (selectedSet.Contains(role.GetDataId()) && role.GetRoleId() == roleId)
			{
				return role.GetDataId() != configId;
			}
			return false;
		}
	}

	private void OnGridToggleStateChanged(MediumItemGridExtendCallback @params)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Invalid comparison between Unknown and I4
		BabelTowerRoleSelectPanel ownerPanel = Data.OwnerPanel;
		if (ownerPanel == null)
		{
			return;
		}
		bool flag = (int)@params.State == 1;
		int dataId = Data.RoleData.GetDataId();
		HashSet<int> selectedRoleSet = RoleSelectModel.Instance.SelectedRoleSet;
		if (flag)
		{
			if (!selectedRoleSet.Contains(dataId))
			{
				selectedRoleSet.Add(dataId);
				ownerPanel.SelectedConfigIds.Add(dataId);
				int count = selectedRoleSet.Count;
				RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(dataId);
				RoleSelectModel.Instance.RoleIndexMap[count] = roleDataById ?? Data.RoleData;
				ownerPanel.OnRoleSelect?.Invoke(Data.RoleData, arg2: true);
			}
		}
		else if (selectedRoleSet.Contains(dataId))
		{
			selectedRoleSet.Remove(dataId);
			ownerPanel.SelectedConfigIds.Remove(dataId);
			RebuildRoleIndexMap(selectedRoleSet);
			ownerPanel.OnRoleSelect?.Invoke(Data.RoleData, arg2: false);
		}
	}

	private void RebuildRoleIndexMap(HashSet<int> selectedSet)
	{
		Dictionary<int, RoleDataBase> roleIndexMap = RoleSelectModel.Instance.RoleIndexMap;
		roleIndexMap.Clear();
		BabelTowerRoleSelectPanel babelTowerRoleSelectPanel = Data?.OwnerPanel;
		int num = 1;
		foreach (int item in selectedSet)
		{
			RoleDataBase roleDataBase = RoleModel.Instance.GetRoleDataById(item);
			if (roleDataBase == null && babelTowerRoleSelectPanel != null)
			{
				roleDataBase = babelTowerRoleSelectPanel.FindRoleDataById(item);
			}
			if (roleDataBase != null)
			{
				roleIndexMap[num] = roleDataBase;
				num++;
			}
		}
	}

	public override void Refresh(BabelTowerRoleListItemData data)
	{
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fd: Unknown result type (might be due to invalid IL or missing references)
		Data = data;
		RoleDataBase roleData = data.RoleData;
		int dataId = roleData.GetDataId();
		bool flag = RoleSelectModel.Instance.SelectedRoleSet.Contains(dataId);
		RoleLevelData levelData = roleData.GetLevelData();
		int? index = null;
		foreach (KeyValuePair<int, RoleDataBase> item in RoleSelectModel.Instance.RoleIndexMap)
		{
			int key = item.Key;
			if (item.Value.GetDataId() == dataId)
			{
				index = key;
				break;
			}
		}
		int roleSkillBranchIndexInGamePlay = RoleModel.Instance.GetRoleSkillBranchIndexInGamePlay(dataId, ESkillBranchCacheType.BabelTower);
		CharacterMediumItemGrid characterMediumItemGrid = new CharacterMediumItemGrid();
		characterMediumItemGrid.ItemConfigId = dataId;
		characterMediumItemGrid.SkinId = roleData.GetRoleSkinId();
		characterMediumItemGrid.IsTrialRoleVisible = roleData.IsTrialRole();
		characterMediumItemGrid.BottomTextId = "Text_LevelShow_Text";
		characterMediumItemGrid.BottomTextParameter = new object[1] { levelData.GetLevel() };
		RoleInfo roleConfig = roleData.GetRoleConfig();
		characterMediumItemGrid.ElementId = roleConfig.ElementId;
		characterMediumItemGrid.Data = roleData;
		characterMediumItemGrid.Index = index;
		characterMediumItemGrid.IsInTeam = null;
		characterMediumItemGrid.SkillBranchIndex = ((roleSkillBranchIndexInGamePlay > -1) ? new int?(roleSkillBranchIndexInGamePlay) : ((int?)null));
		CharacterMediumItemGrid parameters = characterMediumItemGrid;
		RoleGrid.Apply(parameters);
		RoleGrid.GetItemGridExtendToggle().SetToggleStateForce((EToggleState)(flag ? 1 : 0), false, false, false);
	}
}
