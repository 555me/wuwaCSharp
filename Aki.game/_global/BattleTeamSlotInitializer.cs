using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.RoleUi;

public class BattleTeamSlotInitializer
{
	private const int MULTI_SLOT_COUNT = 3;

	private readonly BattleTeamModel Model;

	public BattleTeamSlotInitializer(BattleTeamModel model)
	{
		Model = model;
	}

	public void InitAll()
	{
		if (Model.Context.IsMultiInstanceDungeon)
		{
			InstanceDungeonModel.Instance.SetPrewarFormationDataList();
			InitFromMulti(InstanceDungeonModel.Instance.GetPrewarFormationDataList());
		}
		else
		{
			InitFromSingle();
		}
	}

	public void InitFromMulti(IReadOnlyList<PrewarFormationData> prewarFormations)
	{
		Model.ResetAllSlots();
		foreach (PrewarFormationData prewarFormation in prewarFormations)
		{
			BattleRoleSlotData slot = Model.GetSlot(prewarFormation.GetIndex());
			if (slot == null)
			{
				continue;
			}
			if (prewarFormation.IsEmpty())
			{
				if (prewarFormation.IsLeader())
				{
					Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[Formation] 联机空位", new ReadOnlySpan<(string, object)>(("position", (object)prewarFormation.GetIndex())));
				}
				continue;
			}
			slot.SetRoleData(CreateRoleDataFromPrewar(prewarFormation));
			if (prewarFormation.IsLeader())
			{
				Model.SetLeaderPlayerId(prewarFormation.GetPlayerId());
			}
		}
		if (!Model.LeaderPlayerId.HasValue)
		{
			Model.SetLeaderPlayerId(PlayerInfoModel.Instance.GetId());
		}
	}

	public void RefreshFromMulti(IReadOnlyList<PrewarFormationData> prewarFormations)
	{
		for (int i = 0; i < 3; i++)
		{
			BattleRoleSlotData slot = Model.GetSlot(i + 1);
			if (i + 1 > prewarFormations.Count)
			{
				slot.ResetRoleData();
			}
			else
			{
				slot.SetRoleDataByPrewarInfo(prewarFormations[i]);
			}
		}
	}

	private void InitFromSingle()
	{
		Model.ResetAllSlots();
		int? id = PlayerInfoModel.Instance.GetId();
		Model.SetLeaderPlayerId(id);
		Model.InitTrailRoleInstance();
		if (!TryInitFromAutoRole())
		{
			if (Model.Context.HasAnyLimit)
			{
				Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[Formation] 单机存在编队限制,跳过自动装配", default(ReadOnlySpan<(string, object)>));
			}
			else if (!TryInitFromTower() && !TryInitFromAbyss())
			{
				InitFromCurrentFormation();
			}
		}
	}

	private bool TryInitFromAutoRole()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		Nullable fightFormation = Model.Context.GetFightFormation();
		object obj;
		if (!fightFormation.HasValue)
		{
			obj = null;
		}
		else
		{
			FightFormation valueOrDefault = fightFormation.GetValueOrDefault();
			obj = valueOrDefault.GetAutoRoleArray();
		}
		int[] array = (int[])obj;
		if (array == null || array.Length == 0)
		{
			return false;
		}
		Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[Formation] AutoRole 装配", new ReadOnlySpan<(string, object)>(("autoRoleGroupIdList", (object)array)));
		int num = 1;
		int[] array2 = array;
		foreach (int num2 in array2)
		{
			BattleRoleSlotData slot = Model.GetSlot(num);
			if (slot != null)
			{
				if (!Model.TrialRoleInstanceMap.TryGetValue(num2, out RoleDataBase value))
				{
					Log.Instance.Warn((ELogModule)45, (ELogAuthor)108, "[Formation] AutoRole 配置的角色不在试用角色 Map 中", new ReadOnlySpan<(string, object)>(("groupConfigId", (object)num2)));
					continue;
				}
				slot.SetRoleData(CreateRoleDataFromInstance(value));
				num++;
			}
		}
		return true;
	}

	private bool TryInitFromTower()
	{
		TowerModel instance = TowerModel.Instance;
		if (!instance.IsOpenFloorFormation())
		{
			return false;
		}
		List<int> floorFormation = instance.GetFloorFormation(instance.CurrentSelectFloor);
		List<int> list;
		if (instance.CheckInTower())
		{
			list = ((floorFormation != null && floorFormation.Count > 0) ? floorFormation : instance.CurrentTowerFormation);
		}
		else
		{
			list = floorFormation;
		}
		if (list == null || list.Count == 0)
		{
			return true;
		}
		ApplyRoleIdList(list, reset: true);
		return true;
	}

	private bool TryInitFromAbyss()
	{
		DangoAbyssModel instance = DangoAbyssModel.Instance;
		if (instance == null || !instance.GetInAbyssFlow())
		{
			return false;
		}
		int currentSelectChallengeId = instance.CurrentSelectChallengeId;
		int[] formationSelectRoleList = instance.GetFormationSelectRoleList(currentSelectChallengeId);
		if (formationSelectRoleList.Length == 0)
		{
			formationSelectRoleList = instance.GetFormationSelectRoleList(currentSelectChallengeId - 1);
		}
		if (formationSelectRoleList.Length == 0)
		{
			return false;
		}
		List<RoleDataBase> roleList = Model.GetRoleList();
		List<int> list = new List<int>();
		int[] array = formationSelectRoleList;
		foreach (int num in array)
		{
			bool flag = false;
			foreach (RoleDataBase item in roleList)
			{
				if (item.GetDataId() == num)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				list.Add(num);
			}
		}
		if (list.Count == 0)
		{
			return false;
		}
		ApplyRoleIdList(list, reset: false);
		return true;
	}

	private void InitFromCurrentFormation()
	{
		string playerName = FunctionModel.Instance.GetPlayerName();
		int value = PlayerInfoModel.Instance.GetId().Value;
		FormationData currentFormationData = FormationModel.Instance.CurrentFormationData;
		if (currentFormationData == null)
		{
			return;
		}
		int maxLimitRoleCount = Model.Context.MaxLimitRoleCount;
		int num = 1;
		foreach (FormationRoleData value2 in currentFormationData.GetRoleDataMap().Values)
		{
			if (value2.ConfigId > 0 && value2.PlayerId == value && (maxLimitRoleCount <= 0 || num <= maxLimitRoleCount) && Model.Context.CanAddRoleToEditTeam(value2.ConfigId))
			{
				BattleRoleSlotData slot = Model.GetSlot(num);
				if (slot != null)
				{
					int level = RoleModel.Instance.GetRoleDataById(value2.ConfigId)?.GetLevelData().GetLevel() ?? 0;
					BattleRoleData battleRoleData = new BattleRoleData();
					battleRoleData.Init(value, value2.ConfigId, value2.RoleSkinId, 1, playerName, level, isSelf: true, isReady: true);
					slot.SetRoleData(battleRoleData);
					num++;
				}
			}
		}
	}

	public void ApplyRoleIdList(IReadOnlyList<int> roleIdArray, bool reset)
	{
		if (reset)
		{
			Model.ResetAllSlots();
		}
		List<BattleRoleSlotData> allSlots = Model.GetAllSlots();
		RoleModel instance = RoleModel.Instance;
		for (int i = 0; i < roleIdArray.Count && i < allSlots.Count; i++)
		{
			int num = roleIdArray[i];
			BattleRoleSlotData battleRoleSlotData = allSlots[i];
			RoleDataBase roleDataById = instance.GetRoleDataById(num);
			BattleRoleData battleRoleData = battleRoleSlotData.RoleData;
			if (battleRoleData == null)
			{
				battleRoleData = ((roleDataById != null) ? CreateRoleDataFromInstance(roleDataById) : CreateEmptyRoleData(num));
			}
			battleRoleData.ConfigId = num;
			battleRoleData.Level = roleDataById?.GetLevelData().GetLevel() ?? 0;
			battleRoleSlotData.SetRoleData(battleRoleData);
		}
	}

	public BattleRoleData CreateRoleDataFromPrewar(PrewarFormationData prewar)
	{
		BattleRoleData battleRoleData = new BattleRoleData();
		battleRoleData.Init(prewar.GetPlayerId(), prewar.GetConfigId(), prewar.GetSkinId(), prewar.GetOnlineNumber(), prewar.GetPlayerName(), prewar.GetLevel(), prewar.IsSelf(), prewar.GetIsReady());
		battleRoleData.ThirdPartyOnlineId = prewar.GetPlayerOnlineId();
		return battleRoleData;
	}

	public BattleRoleData CreateRoleDataFromInstance(RoleDataBase roleInstance)
	{
		BattleRoleData battleRoleData = new BattleRoleData();
		battleRoleData.Init(PlayerInfoModel.Instance.GetId().Value, roleInstance.GetDataId(), roleInstance.GetRoleSkinId(), 1, PlayerInfoModel.Instance.GetAccountName(), roleInstance.GetLevelData().GetLevel(), isSelf: true, Model.IsSelfReady);
		return battleRoleData;
	}

	public BattleRoleData CreateEmptyRoleData(int roleConfigId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleConfigId);
		int num;
		if (!roleConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			RoleInfo valueOrDefault = roleConfig.GetValueOrDefault();
			num = valueOrDefault.SkinId;
		}
		int skinId = num;
		BattleRoleData battleRoleData = new BattleRoleData();
		battleRoleData.Init(PlayerInfoModel.Instance.GetId().Value, roleConfigId, skinId, 1, PlayerInfoModel.Instance.GetAccountName(), 0, isSelf: true, Model.IsSelfReady);
		return battleRoleData;
	}
}
