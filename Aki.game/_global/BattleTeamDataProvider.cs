using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.RoleUi;

public class BattleTeamDataProvider : IFormationProvider
{
	private const int HEALTH_ID_FOR_TRIAL = 3;

	public IRoleSlotDisplayData BuildSlotDisplayData(int position)
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		BattleTeamModel instance = BattleTeamModel.Instance;
		BattleRoleData battleRoleData = instance.GetSlot(position)?.RoleData;
		if (battleRoleData == null)
		{
			return BuildEmptySlotDto();
		}
		bool isMultiInstanceDungeon = instance.Context.IsMultiInstanceDungeon;
		int num = CreatureModel.Instance?.GetPlayerId() ?? 0;
		int playerId = battleRoleData.PlayerId;
		bool flag = playerId == num || playerId == 0;
		string text = "";
		int num2 = 0;
		if (isMultiInstanceDungeon)
		{
			text = battleRoleData.Name;
			num2 = battleRoleData.OnlineIndex ?? 1;
		}
		else
		{
			text = RoleModel.Instance.GetRoleName(battleRoleData.ConfigId);
			num2 = 0;
		}
		bool flag2 = RoleUtils.IsTrialRole(battleRoleData.ConfigId);
		bool isDead = false;
		if (flag && !flag2 && !TowerModel.Instance.IsOpenFloorFormation() && !LordGymController.Instance.IsInLordGymDungeon())
		{
			isDead = FormationModel.Instance?.IsRoleDead(battleRoleData.ConfigId) ?? false;
		}
		IRoleSlotDisplayData.PrepareData prepare = null;
		bool isRoleConflict;
		int num3;
		if (isMultiInstanceDungeon)
		{
			isRoleConflict = instance.IsRoleConflict(playerId, battleRoleData.ConfigId);
			if (!TowerDefenseController.Instance.CheckInUiFlow())
			{
				DangoAbyssModel instance2 = DangoAbyssModel.Instance;
				if (instance2 == null || !instance2.CheckInAbyssEditFormationState())
				{
					num3 = ((MultiMotorModel.Instance?.CheckInMultiMotorEditFormationState() ?? false) ? 1 : 0);
					goto IL_0132;
				}
			}
			num3 = 1;
			goto IL_0132;
		}
		goto IL_01ba;
		IL_01ba:
		return new IRoleSlotDisplayData
		{
			ConfigId = battleRoleData.ConfigId,
			SkinId = battleRoleData.SkinId,
			Level = battleRoleData.Level,
			Name = text,
			OnlineIndex = num2,
			PlayerId = playerId,
			ThirdPartyOnlineId = (battleRoleData.ThirdPartyOnlineId ?? ""),
			CanUseSpecialTrialRole = instance.CanUseSpecialTrialRole,
			IsDead = isDead,
			IsTrialRole = flag2,
			IsSelf = flag,
			IsMultiContext = isMultiInstanceDungeon,
			IsThirdPartyVisible = (KuroSdkController.Instance.NeedShowThirdPartyId() && (isMultiInstanceDungeon || GameModeModel.Instance.IsMulti)),
			SkillBranch = BuildSkillBranchDto(battleRoleData.ConfigId, position, playerId),
			Prepare = prepare
		};
		IL_0132:
		bool shouldSuppressByGameplay = (byte)num3 != 0;
		InstanceDungeonModel instance3 = InstanceDungeonModel.Instance;
		MatchTeamInfo matchTeamInfo = instance3.GetMatchTeamInfo();
		int? num4 = ((matchTeamInfo != null) ? new int?(matchTeamInfo.HostId) : ((int?)null));
		prepare = new IRoleSlotDisplayData.PrepareData
		{
			IsRoleConflict = isRoleConflict,
			ShouldSuppressByGameplay = shouldSuppressByGameplay,
			PlayerUiState = ((matchTeamInfo != null) ? new Nullable(instance3.GetPlayerUiState(playerId)) : ((Nullable)null)),
			IsHost = (num4.HasValue && playerId == num4.Value)
		};
		goto IL_01ba;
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
			CanUseSpecialTrialRole = (BattleTeamModel.Instance?.CanUseSpecialTrialRole ?? true),
			IsDead = false,
			IsTrialRole = false,
			IsSelf = true,
			IsMultiContext = (BattleTeamModel.Instance?.Context.IsMultiInstanceDungeon ?? false),
			IsThirdPartyVisible = false
		};
	}

	private IRoleSlotDisplayData.SkillBranchData? BuildSkillBranchDto(int configId, int position, int playerId)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		RoleModel instance = RoleModel.Instance;
		if (!instance.IsRoleHasBranch(configId))
		{
			return null;
		}
		BattleTeamModel instance2 = BattleTeamModel.Instance;
		int? num;
		if (instance2 == null)
		{
			num = null;
		}
		else
		{
			Nullable dungeonConfig = instance2.Context.GetDungeonConfig();
			if (!dungeonConfig.HasValue)
			{
				num = null;
			}
			else
			{
				InstanceDungeon valueOrDefault = dungeonConfig.GetValueOrDefault();
				num = valueOrDefault.InstSubType;
			}
		}
		int? num2 = num;
		bool isHiddenByInstSubType = num2.HasValue && instance.IsInHideSkillBranchInstSubTypeList(num2.Value);
		bool flag = playerId == PlayerInfoModel.Instance.GetId();
		(bool IsMulti, int MultiSkillBranchId) tuple = ResolveSkillBranchMultiInfo(configId, position, playerId);
		bool item = tuple.IsMulti;
		int item2 = tuple.MultiSkillBranchId;
		int activeBranchIndex = ((item && !flag) ? instance.GetRoleBranchIndexById(configId, item2) : instance.GetRoleSkillBranchIndexInCurrentGamePlay(configId));
		return new IRoleSlotDisplayData.SkillBranchData
		{
			IsMulti = item,
			IsSelf = flag,
			IsHiddenByInstSubType = isHiddenByInstSubType,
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
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = BattleTeamModel.Instance?.Context.GetDungeonConfig();
		if (val.HasValue)
		{
			InstanceDungeon value = val.Value;
			return value.InstSubType == 33;
		}
		return false;
	}

	public bool IsDangoInMatch()
	{
		return DangoAbyssModel.Instance?.CheckIsInMatch() ?? false;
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
