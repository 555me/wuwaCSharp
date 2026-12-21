using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.Protocol.Summon;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.NewWorld.Character.Role.Mecha.Utils;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;

[Model(0)]
public class TrialRoleModel : ModelBase
{
	private readonly List<TrialRoleGroupData> TrialRoleGroupList = new List<TrialRoleGroupData>();

	private readonly Dictionary<int, TrialRoleGroupData> TrialRoleGroupMap = new Dictionary<int, TrialRoleGroupData>();

	private readonly Dictionary<ETrialRoleType, List<TrialRoleGroupData>> TrialRoleTypeMap = new Dictionary<ETrialRoleType, List<TrialRoleGroupData>>();

	private readonly Dictionary<ETrialRoleType, TrialRoleGroupData> CurUseTrailRoleMap = new Dictionary<ETrialRoleType, TrialRoleGroupData>();

	private readonly HashSet<int> TrialRoleLvUpSet = new HashSet<int>();

	private readonly string ForbiddenStatTips = "TrialRoleOperateForbidState";

	private static TrialRoleModel? _Instance;

	public static TrialRoleModel Instance => _Instance;

	public void AddTrialRoles(List<ITrialRoleCreateData> dataList)
	{
		foreach (ITrialRoleCreateData data in dataList)
		{
			AddTrialRole(data);
		}
	}

	public void AddTrialRole(ITrialRoleCreateData data)
	{
		int trialRoleId = data.TrialRoleId;
		if (!RoleUtils.IsSpecialTrialRole(trialRoleId))
		{
			return;
		}
		int? num = TrialRoleConfig.Instance?.GetTrialRoleGroupId(trialRoleId);
		if (num.HasValue && !TrialRoleGroupMap.ContainsKey(num.Value))
		{
			TrialRoleGroupData trialRoleGroupData = new TrialRoleGroupData(trialRoleId);
			trialRoleGroupData.SetIsUnlocked(data.IsUnlocked);
			TrialRoleGroupList.Add(trialRoleGroupData);
			TrialRoleGroupMap[trialRoleGroupData.TrialRoleGroupId] = trialRoleGroupData;
			ETrialRoleType trialRoleType = trialRoleGroupData.TrialRoleType;
			if (!TrialRoleTypeMap.ContainsKey(trialRoleType))
			{
				TrialRoleTypeMap[trialRoleType] = new List<TrialRoleGroupData>();
			}
			TrialRoleTypeMap[trialRoleType].Add(trialRoleGroupData);
		}
	}

	public List<TrialRoleGroupData> GetDataListByType(ETrialRoleType trialRoleType)
	{
		if (!TrialRoleTypeMap.TryGetValue(trialRoleType, out List<TrialRoleGroupData> value))
		{
			return new List<TrialRoleGroupData>();
		}
		List<TrialRoleGroupData> list = new List<TrialRoleGroupData>(value.Count);
		foreach (TrialRoleGroupData item in value)
		{
			if (item.IsUnlocked())
			{
				list.Add(item);
			}
		}
		foreach (TrialRoleGroupData item2 in value)
		{
			if (!item2.IsUnlocked())
			{
				list.Add(item2);
			}
		}
		return list;
	}

	public TrialRoleGroupData? GetDataByGroupId(int groupId)
	{
		if (TrialRoleGroupMap.TryGetValue(groupId, out TrialRoleGroupData value))
		{
			return value;
		}
		return null;
	}

	public TrialRoleGroupData? GetCurUseTrialRole(ETrialRoleType trialRoleType)
	{
		if (CurUseTrailRoleMap.TryGetValue(trialRoleType, out TrialRoleGroupData value))
		{
			return value;
		}
		return null;
	}

	public void SetCurUseTrialRole(int trialRoleId, roleInfo trialRoleInfo)
	{
		if (!RoleUtils.IsTrialRole(trialRoleId))
		{
			return;
		}
		int? num = TrialRoleConfig.Instance?.GetTrialRoleGroupId(trialRoleId);
		if (num.HasValue)
		{
			SetCurUseTrialRoleByGroupId(num.Value);
			if (trialRoleInfo != null)
			{
				ETrialRoleType trialRoleType = RoleUtils.GetTrialRoleType(trialRoleId);
				GetCurUseTrialRole(trialRoleType)?.SetActivatedRoleAttr(trialRoleInfo.BaseProp, trialRoleInfo.AddProp);
			}
		}
	}

	public void SetCurUseTrialRoleByGroupId(int groupId)
	{
		if (TrialRoleGroupMap.TryGetValue(groupId, out TrialRoleGroupData value))
		{
			ETrialRoleType trialRoleType = value.TrialRoleType;
			TrialRoleGroupData trialRoleGroupData = null;
			if (CurUseTrailRoleMap.TryGetValue(trialRoleType, out TrialRoleGroupData value2))
			{
				trialRoleGroupData = value2;
			}
			trialRoleGroupData?.TrialRoleData?.SetIsVisibleInFormation(value: false);
			trialRoleGroupData?.TrialRoleData?.SetIsVisibleInRoleSystem(value: false);
			CurUseTrailRoleMap[trialRoleType] = value;
			value.TrialRoleData?.SetIsVisibleInFormation(value: true);
			value.TrialRoleData?.SetIsVisibleInRoleSystem(value: true);
			EventSystem.Instance.Emit(EEventName.OnCurTrialRoleGroupChanged, trialRoleGroupData?.TrialRoleGroupId, value.TrialRoleGroupId);
		}
	}

	public void SetGroupTrialRoleId(int trialRoleId, roleInfo? trialRoleInfo)
	{
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		int? num = TrialRoleConfig.Instance?.GetTrialRoleGroupId(trialRoleId);
		if (!num.HasValue || !TrialRoleGroupMap.TryGetValue(num.Value, out TrialRoleGroupData value))
		{
			return;
		}
		if (value.IsLocked())
		{
			SaveTrialRoleUnlockRedDotById(value.TrialRoleGroupId, isUnlock: true);
		}
		int trialRoleId2 = value.TrialRoleId;
		value.SetActivatedTrialRoleId(trialRoleId);
		value.SetIsUnlocked(isUnlocked: true);
		bool flag = GetCurUseTrialRole(value.TrialRoleType) == value;
		value.SetIsVisibleInFormation(flag);
		value.SetIsVisibleInRoleSystem(flag);
		if (trialRoleInfo != null)
		{
			value.SetActivatedRoleAttr(trialRoleInfo.BaseProp, trialRoleInfo.AddProp);
		}
		List<int> list = FormationModel.Instance.CurrentFormationData?.RoleIdList;
		if (list != null && list.Contains(trialRoleId))
		{
			Nullable val = TrialRoleConfig.Instance?.GetTrialRoleConfig(trialRoleId2);
			Nullable val2 = TrialRoleConfig.Instance?.GetTrialRoleConfig(trialRoleId);
			if (val.HasValue && val2.HasValue)
			{
				TrialRoleInfo value2 = val2.Value;
				int level = value2.Level;
				value2 = val.Value;
				if (level > value2.Level)
				{
					TrialRoleLvUpSet.Add(num.Value);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.OnGroupTrialRoleChanged, trialRoleId2, trialRoleId, value.TrialRoleGroupId);
	}

	public void SaveTrialRoleUnlockRedDotById(int groupId, bool isUnlock)
	{
		ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.TrialRoleGroupUnlock, (EClientStorageSystemIdType)91);
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)91) as ServerStorageSet;
		if (isUnlock != serverStorageSet.Has(groupId))
		{
			if (isUnlock)
			{
				serverStorageSet.Add(groupId);
			}
			else
			{
				serverStorageSet.Remove(groupId);
			}
			EventSystem.Instance.Emit(EEventName.OnGroupTrialRoleRedDotUpdate);
		}
	}

	public bool GetTrialRoleUnlockRedDotById(int groupId)
	{
		ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.TrialRoleGroupUnlock, (EClientStorageSystemIdType)91);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)91) as ServerStorageSet).Has(groupId);
	}

	public bool GetUpgradeRedDotById(int groupId)
	{
		return GetDataByGroupId(groupId)?.CanUpgrade() ?? false;
	}

	public bool CheckCanOperateTrialRole()
	{
		ScrollingTipsController instance = ScrollingTipsController.Instance;
		if (!FunctionModel.Instance.IsOpen(10007))
		{
			return false;
		}
		if (FunctionModel.Instance.IsLockByBehaviorTree(10007))
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (!RoleModel.Instance.CanUseSpecialTrialRole())
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (InstanceDungeonEntranceController.Instance.CheckInstanceShieldView(EUiViewName.Formation2DView) || InstanceDungeonEntranceController.Instance.CheckInstanceShieldView(EUiViewName.Formation3DView))
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		SceneTeamModel instance2 = SceneTeamModel.Instance;
		if (instance2.IsPhantomTeam)
		{
			instance.ShowTipsById("PhantomFormationEnterFormationTip");
			return false;
		}
		EntityHandle getCurrentEntity = instance2.GetCurrentEntity;
		if (getCurrentEntity == null || !getCurrentEntity.Valid)
		{
			return false;
		}
		int playerId = CreatureModel.Instance.GetPlayerId();
		if (instance2.GetCurrentGroupLivingState(playerId) == ETeamLivingState.Dead)
		{
			return false;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		BaseTagComponent baseTagComponent = ((entity != null) ? ((Entity)entity).GetComponent<BaseTagComponent>() : null);
		if (baseTagComponent == null || !((EntityComponent)baseTagComponent).Valid)
		{
			return false;
		}
		WorldEntity? entity2 = getCurrentEntity.Entity;
		CharacterBuffComponent characterBuffComponent = ((entity2 != null) ? ((Entity)entity2).GetComponent<CharacterBuffComponent>() : null);
		if (characterBuffComponent == null || !((EntityComponent)characterBuffComponent).Valid)
		{
			return false;
		}
		WorldEntity? entity3 = getCurrentEntity.Entity;
		RoleDriveVehicleComponent roleDriveVehicleComponent = ((entity3 != null) ? ((Entity)entity3).GetComponent<RoleDriveVehicleComponent>() : null);
		if (roleDriveVehicleComponent != null && roleDriveVehicleComponent.IsOnVehicle)
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (MechaFunctionUtils.CurrentIsOnMecha())
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (RoleController.Instance.IsInRoleTrial())
		{
			instance.ShowTipsById(ForbiddenStatTips);
			GenericPromptController.Instance.ShowPromptByCode("TrialRoleTeamLimit");
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.水中"]))
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.探索技能.水下战斗区域开启.处于区域内部"]))
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.溺水"]))
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]))
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.逻辑状态.进入战斗"]))
		{
			instance.ShowTipsById("ForbiddenActionInFight");
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.攀爬"]))
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.Common.BUFF通用标识.不能切人"]))
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (baseTagComponent.HasTag(GameplayTagDefine.EGameplayTagId["角色.BaseRole.技能通用标识.幻象变身中"]))
		{
			EntityHandle summonedEntity = PhantomUtil.GetSummonedEntity((Entity)(object)getCurrentEntity.Entity, (ESummonType)1);
			if (summonedEntity != null)
			{
				WorldEntity? entity4 = summonedEntity.Entity;
				if (entity4 != null && ((Entity)entity4).GetComponent<BaseTagComponent>()?.HasTag(GameplayTagDefine.EGameplayTagId["行为状态.位置状态.空中"]) == true)
				{
					instance.ShowTipsById(ForbiddenStatTips);
					return false;
				}
			}
		}
		if (characterBuffComponent.GetBuffTotalStackById(90003001L) > 0)
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		WorldEntity? entity5 = getCurrentEntity.Entity;
		CharacterWalkOnWaterComponent characterWalkOnWaterComponent = ((entity5 != null) ? ((Entity)entity5).GetComponent<CharacterWalkOnWaterComponent>() : null);
		if (characterWalkOnWaterComponent != null && characterWalkOnWaterComponent.WalkOnWaterStage > EWalkOnWaterStage.None)
		{
			instance.ShowTipsById(ForbiddenStatTips);
			return false;
		}
		if (instance2.CurrentGroupType != ETeamGroupType.Battle)
		{
			return false;
		}
		return true;
	}

	public void SetTrialRoleVisibility(int roleId, bool isVisible)
	{
		if (RoleUtils.IsSpecialTrialRole(roleId) && RoleModel.Instance.GetRoleDataById(roleId) is RoleSpecialRobotData roleSpecialRobotData)
		{
			roleSpecialRobotData.SetIsVisibleInFormation(isVisible);
			roleSpecialRobotData.SetIsVisibleInRoleSystem(isVisible);
		}
	}

	public static TrialRoleModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new TrialRoleModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TrialRoleModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
