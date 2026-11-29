using System;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;

public class FormationDataProvider : IFormationProvider
{
	private const int HEALTH_ID_FOR_TRIAL = 3;

	public IRoleSlotDisplayData BuildSlotDisplayData(int formationId, int position)
	{
		FormationModel instance = FormationModel.Instance;
		if (instance == null)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("formationId", formationId);
			buffer[1] = ("position", position);
			instance2.Error((ELogModule)45, (ELogAuthor)108, "FormationDataProvider.BuildSlotDisplayData: FormationModel 未就绪", (ReadOnlySpan<(string, object)>)buffer);
			return BuildEmptySlotDto();
		}
		bool flag = GameModeModel.Instance?.IsMulti ?? false;
		int num = CreatureModel.Instance?.GetPlayerId() ?? 0;
		if (!instance.IsMyPosition(position))
		{
			return BuildTeammateSlotDto(formationId, position, num);
		}
		int editingRoleId = instance.GetEditingRoleId(formationId, position);
		if (editingRoleId <= 0)
		{
			return BuildEmptySlotDto();
		}
		RoleDataBase roleDataBase = RoleModel.Instance?.GetRoleDataById(editingRoleId);
		if (roleDataBase == null)
		{
			return BuildEmptySlotDto();
		}
		RoleModel instance3 = RoleModel.Instance;
		RoleLevelData levelData = roleDataBase.GetLevelData();
		int roleSkinId = roleDataBase.GetRoleSkinId();
		int level = levelData.GetLevel();
		string thirdPartyOnlineId = PlayerInfoModel.Instance?.GetThirdPartyOnlineId() ?? "";
		string text = "";
		int onlineIndex = 0;
		if (flag)
		{
			text = FunctionModel.Instance?.GetPlayerName() ?? "";
			onlineIndex = OnlineModel.Instance?.GetCurrentTeamListById(num)?.PlayerNumber ?? 1;
		}
		else
		{
			text = instance3.GetRoleName(editingRoleId);
		}
		bool flag2 = roleDataBase.IsTrialRole();
		bool isDead = false;
		if (!flag2 && !TowerModel.Instance.IsOpenFloorFormation() && !LordGymController.Instance.IsInLordGymDungeon())
		{
			isDead = instance.IsRoleDead(editingRoleId);
		}
		return new IRoleSlotDisplayData
		{
			ConfigId = editingRoleId,
			SkinId = roleSkinId,
			Level = level,
			Name = text,
			OnlineIndex = onlineIndex,
			PlayerId = num,
			ThirdPartyOnlineId = thirdPartyOnlineId,
			CanUseSpecialTrialRole = (RoleModel.Instance?.CanUseSpecialTrialRole() ?? true),
			IsDead = isDead,
			IsTrialRole = flag2,
			IsSelf = true,
			IsMultiContext = flag,
			IsThirdPartyVisible = (KuroSdkController.Instance.NeedShowThirdPartyId() & flag),
			SkillBranch = BuildSkillBranchDto(editingRoleId, position, num)
		};
	}

	private IRoleSlotDisplayData BuildTeammateSlotDto(int formationId, int position, int selfPlayerId)
	{
		FormationRoleData formationRoleData = FormationModel.Instance.GetFormationData(formationId)?.GetRoleDataByPosition(position);
		if (formationRoleData == null)
		{
			return BuildEmptySlotDto();
		}
		int playerId = formationRoleData.PlayerId;
		bool flag = GameModeController.Instance.IsInInstance();
		ScenePlayerData scenePlayerData = CreatureModel.Instance?.GetScenePlayerData(playerId);
		if (flag && scenePlayerData == null)
		{
			return BuildEmptySlotDto();
		}
		WorldTeamPlayerFightInfo worldTeamPlayerFightInfo = OnlineModel.Instance?.GetWorldTeamPlayerFightInfo(playerId);
		OnlineTeamData onlineTeamData = OnlineModel.Instance?.GetCurrentTeamListById(playerId);
		if (onlineTeamData != null)
		{
			formationRoleData.OnlineIndex = onlineTeamData.PlayerNumber;
		}
		if (worldTeamPlayerFightInfo != null)
		{
			string text = worldTeamPlayerFightInfo.Name ?? "";
			if (text != "")
			{
				text = onlineTeamData?.GetRawName() ?? text;
			}
			formationRoleData.PlayerName = text;
		}
		string value;
		if (Info.Instance.IsPs5Platform())
		{
			value = ((onlineTeamData != null) ? onlineTeamData.PlayerDetails.PsnUserId : null);
		}
		else
		{
			value = ((onlineTeamData != null) ? onlineTeamData.PlayerDetails.XboxUserId : null);
		}
		formationRoleData.ThirdPartyOnlineId = (string.IsNullOrEmpty(value) ? "" : onlineTeamData.GetOnlineName());
		bool flag2 = GameModeModel.Instance?.IsMulti ?? false;
		return new IRoleSlotDisplayData
		{
			ConfigId = formationRoleData.ConfigId,
			SkinId = formationRoleData.RoleSkinId,
			Level = formationRoleData.Level,
			Name = (formationRoleData.PlayerName ?? ""),
			OnlineIndex = (formationRoleData.OnlineIndex ?? 1),
			PlayerId = playerId,
			ThirdPartyOnlineId = (formationRoleData.ThirdPartyOnlineId ?? ""),
			CanUseSpecialTrialRole = false,
			IsDead = false,
			IsTrialRole = false,
			IsSelf = (playerId == selfPlayerId),
			IsMultiContext = flag2,
			IsThirdPartyVisible = (KuroSdkController.Instance.NeedShowThirdPartyId() & flag2),
			SkillBranch = BuildSkillBranchDto(formationRoleData.ConfigId, position, playerId),
			Equip = formationRoleData.Equip
		};
	}

	private IRoleSlotDisplayData BuildEmptySlotDto()
	{
		return new IRoleSlotDisplayData
		{
			ConfigId = 0,
			SkinId = 0,
			Level = 0,
			Name = "",
			OnlineIndex = 0,
			PlayerId = 0,
			ThirdPartyOnlineId = "",
			CanUseSpecialTrialRole = true,
			IsDead = false,
			IsTrialRole = false,
			IsSelf = true,
			IsMultiContext = false,
			IsThirdPartyVisible = false
		};
	}

	private IRoleSlotDisplayData.SkillBranchData? BuildSkillBranchDto(int configId, int position, int playerId)
	{
		RoleModel instance = RoleModel.Instance;
		if (!instance.IsRoleHasBranch(configId))
		{
			return null;
		}
		bool flag = playerId == PlayerInfoModel.Instance.GetId();
		(bool IsMulti, int MultiSkillBranchId) tuple = ResolveSkillBranchMultiInfo(configId, position, playerId);
		bool item = tuple.IsMulti;
		int item2 = tuple.MultiSkillBranchId;
		int activeBranchIndex = ((item && !flag) ? instance.GetRoleBranchIndexById(configId, item2) : instance.GetRoleSkillBranchIndexInCurrentGamePlay(configId));
		return new IRoleSlotDisplayData.SkillBranchData
		{
			IsMulti = item,
			IsSelf = flag,
			IsHiddenByInstSubType = false,
			ActiveBranchIndex = activeBranchIndex
		};
	}

	private (bool IsMulti, int MultiSkillBranchId) ResolveSkillBranchMultiInfo(int configId, int position, int playerId)
	{
		InstanceDungeonModel instance = InstanceDungeonModel.Instance;
		if (instance.GetMatchTeamInfo() != null)
		{
			PrewarFormationData prewarFormationData = null;
			foreach (PrewarFormationData prewarFormationData2 in instance.GetPrewarFormationDataList())
			{
				if (prewarFormationData2.GetPlayerId() == playerId && prewarFormationData2.GetConfigId() == configId)
				{
					prewarFormationData = prewarFormationData2;
					break;
				}
			}
			return (IsMulti: true, MultiSkillBranchId: prewarFormationData?.GetMultiSkillBranchId() ?? 0);
		}
		if (GameModeModel.Instance.IsMulti)
		{
			return (IsMulti: true, MultiSkillBranchId: FormationModel.Instance.GetCurrentFormationSkillBranchId(position));
		}
		return (IsMulti: false, MultiSkillBranchId: 0);
	}

	public Vector? GetRoleSkinOffset(int skinId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		RoleSkinData roleSkinData = RoleSkinModel.Instance?.GetRoleSkinData(skinId);
		if (roleSkinData == null)
		{
			return null;
		}
		RoleSkin roleSkinConfig = roleSkinData.GetRoleSkinConfig();
		return Vector.Create(roleSkinConfig.FormationOffset);
	}

	public int ResolveSafePlayerId(int? slotPlayerId)
	{
		int value = PlayerInfoModel.Instance.GetId().Value;
		if (!slotPlayerId.HasValue || slotPlayerId <= 0)
		{
			return value;
		}
		return slotPlayerId.Value;
	}

	public bool IsCurrentDungeonDangoAbyss()
	{
		return false;
	}

	public bool IsDangoInMatch()
	{
		return false;
	}

	public bool ResolveSpecialTrialDeadState(int roleId)
	{
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(roleId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.ConfigId,
			OnlyMyRole = true
		});
		if (teamItem != null && teamItem.EntityHandle != null && teamItem.EntityHandle.Entity != null)
		{
			return FormationModel.Instance.IsRoleDead(roleId);
		}
		return ((RoleModel.Instance.GetRoleDataById(roleId)?.GetAttributeData())?.GetAttrValueById(3) ?? 0) <= 0;
	}
}
