using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.RoleUi;

public class BattleTeamModel : ModelBase
{
	private readonly Dictionary<int, BattleRoleSlotData> RoleSlotDataMap = new Dictionary<int, BattleRoleSlotData>();

	private int? CurrentEditPosition;

	private int? LeaderPlayerIdInternal;

	public readonly Dictionary<int, RoleDataBase> TrialRoleInstanceMap = new Dictionary<int, RoleDataBase>();

	private List<int>? CurrentGenderRoleList;

	public readonly BattleTeamDungeonContext Context = new BattleTeamDungeonContext();

	public bool NeedEntrance = true;

	public bool IsFormTeleportAction;

	public IFastReturnDungeonContext? FastReturnDungeonContext;

	public bool CanUseSpecialTrialRole;

	private readonly BattleTeamSlotInitializer Initializer;

	private static BattleTeamModel? _Instance;

	public bool IsInInstanceDungeon => GameModeController.Instance.IsInInstance();

	public int? LeaderPlayerId => LeaderPlayerIdInternal;

	public bool IsLeaderSelf
	{
		get
		{
			if (!LeaderPlayerIdInternal.HasValue)
			{
				return false;
			}
			return PlayerInfoModel.Instance.GetId() == LeaderPlayerIdInternal;
		}
	}

	public BattleRoleSlotData? CurrentEditRoleSlotData
	{
		get
		{
			if (!CurrentEditPosition.HasValue)
			{
				return null;
			}
			return GetSlot(CurrentEditPosition.Value);
		}
	}

	public List<int> AllRoleConfigIdList
	{
		get
		{
			List<int> list = new List<int>();
			foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
			{
				int? num = value.RoleData?.ConfigId;
				if (num.HasValue && num != 0)
				{
					list.Add(num.Value);
				}
			}
			return list;
		}
	}

	public (List<int>, List<int>) OwnRoleConfigIdList
	{
		get
		{
			List<int> list = new List<int>();
			List<int> list2 = new List<int>();
			int? id = PlayerInfoModel.Instance.GetId();
			foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
			{
				BattleRoleData roleData = value.RoleData;
				if (roleData != null && roleData.PlayerId == id)
				{
					list.Add(roleData.ConfigId);
					list2.Add(value.Position - 1);
				}
			}
			return (list, list2);
		}
	}

	public int OwnRoleCountInRoleSlot => GetAllSelfRoleData().Count;

	public int RoleCountInRoleSlot
	{
		get
		{
			int num = 0;
			foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
			{
				if (value.HasRole)
				{
					num++;
				}
			}
			return num;
		}
	}

	public bool IsAllRoleDie
	{
		get
		{
			foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
			{
				BattleRoleData roleData = value.RoleData;
				if (roleData != null)
				{
					if (RoleUtils.IsTrialRole(roleData.ConfigId))
					{
						return false;
					}
					if (!RoleUtils.IsRoleDead(roleData.ConfigId))
					{
						return false;
					}
				}
			}
			return true;
		}
	}

	public bool HasSameRole
	{
		get
		{
			foreach (BattleRoleData allSelfRoleDatum in GetAllSelfRoleData())
			{
				int num = ResolveParentRoleId(allSelfRoleDatum);
				foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
				{
					BattleRoleData roleData = value.RoleData;
					if (roleData != null && roleData != allSelfRoleDatum && ResolveParentRoleId(roleData) == num)
					{
						return true;
					}
				}
			}
			return false;
		}
	}

	public bool HasSpecialTrialRole
	{
		get
		{
			foreach (BattleRoleData allSelfRoleDatum in GetAllSelfRoleData())
			{
				if (RoleUtils.IsSpecialTrialRole(allSelfRoleDatum.ConfigId))
				{
					return true;
				}
			}
			return false;
		}
	}

	public List<int> SelfRoleSlotDataRoleIdList
	{
		get
		{
			List<int> list = new List<int>();
			foreach (BattleRoleData allSelfRoleDatum in GetAllSelfRoleData())
			{
				if (allSelfRoleDatum.ConfigId > 0)
				{
					list.Add(allSelfRoleDatum.ConfigId);
				}
			}
			return list;
		}
	}

	public bool IsAllReady
	{
		get
		{
			int? id = PlayerInfoModel.Instance.GetId();
			bool isLeaderSelf = IsLeaderSelf;
			foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
			{
				BattleRoleData roleData = value.RoleData;
				if (roleData != null && (!isLeaderSelf || roleData.PlayerId != id) && !roleData.IsReady)
				{
					return false;
				}
			}
			return true;
		}
	}

	public bool IsSelfReady
	{
		get
		{
			int? id = PlayerInfoModel.Instance.GetId();
			return InstanceDungeonModel.Instance.GetPrewarPlayerReadyState(id.Value);
		}
	}

	public static BattleTeamModel Instance => _Instance;

	public BattleTeamModel()
	{
		Initializer = new BattleTeamSlotInitializer(this);
		for (int i = 1; i <= 4; i++)
		{
			RoleSlotDataMap[i] = new BattleRoleSlotData(i);
		}
	}

	public BattleRoleSlotData? GetSlot(int position)
	{
		if (RoleSlotDataMap.TryGetValue(position, out BattleRoleSlotData value))
		{
			return value;
		}
		return null;
	}

	public List<BattleRoleSlotData> GetAllSlots()
	{
		return new List<BattleRoleSlotData>(RoleSlotDataMap.Values);
	}

	public void ResetAllSlots()
	{
		foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
		{
			value.ResetRoleData();
		}
		TrialRoleInstanceMap.Clear();
		Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[Formation] 还原所有战前编队数据", default(ReadOnlySpan<(string, object)>));
	}

	public void InitAllRoleSlotData()
	{
		Initializer.InitAll();
		EventSystem.Instance.Emit(EEventName.OnRefreshBattleRoleSlot, Context.IsMultiInstanceDungeon ? ERefreshRoleSlotReason.InitPrewarTeamOnline : ERefreshRoleSlotReason.InitPrewarTeamOffline);
		PrintRoleSlotsDebugString();
	}

	public void RefreshAllMultiRoleData()
	{
		IReadOnlyList<PrewarFormationData> prewarFormationDataList = InstanceDungeonModel.Instance.GetPrewarFormationDataList();
		Initializer.RefreshFromMulti(prewarFormationDataList);
		EventSystem.Instance.Emit(EEventName.OnRefreshBattleRoleSlot, ERefreshRoleSlotReason.RefreshPrewarTeamOnline);
	}

	public void InitTrailRoleInstance()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		TrialRoleInstanceMap.Clear();
		Nullable fightFormation = Context.GetFightFormation();
		object obj;
		if (!fightFormation.HasValue)
		{
			obj = null;
		}
		else
		{
			FightFormation valueOrDefault = fightFormation.GetValueOrDefault();
			obj = valueOrDefault.GetTrialRoleArray();
		}
		int[] array = (int[])obj;
		if (array == null)
		{
			return;
		}
		RoleModel instance = RoleModel.Instance;
		RoleConfig instance2 = RoleConfig.Instance;
		int[] array2 = array;
		foreach (int num in array2)
		{
			if (!TrialRoleInstanceMap.ContainsKey(num))
			{
				RoleDataBase roleDataById = instance.GetRoleDataById(instance2.GetTrialRoleIdConfigByGroupId(num));
				if (roleDataById != null)
				{
					TrialRoleInstanceMap[num] = roleDataById;
				}
			}
		}
	}

	public void ApplyRoleIdList(int[] roleIdArray, bool reset)
	{
		Initializer.ApplyRoleIdList(roleIdArray, reset);
		EventSystem.Instance.Emit(EEventName.OnRefreshBattleRoleSlot, ERefreshRoleSlotReason.SetTeamByRoleId);
	}

	public BattleRoleData CreateRoleDataFromRoleInstance(RoleDataBase roleInstance)
	{
		return Initializer.CreateRoleDataFromInstance(roleInstance);
	}

	public BattleRoleData CreateRoleDataFromPrewar(PrewarFormationData prewar)
	{
		return Initializer.CreateRoleDataFromPrewar(prewar);
	}

	public BattleRoleData CreateEmptyRoleData(int roleConfigId)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		int value = PlayerInfoModel.Instance.GetId().Value;
		string accountName = PlayerInfoModel.Instance.GetAccountName();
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
		battleRoleData.Init(value, roleConfigId, skinId, 1, accountName, 0, isSelf: true, IsSelfReady);
		return battleRoleData;
	}

	public void SetLeaderPlayerId(int? playerId)
	{
		Log.Instance.Info((ELogModule)45, (ELogAuthor)108, "[Formation] 设置队长", new ReadOnlySpan<(string, object)>(("playerId", (object)playerId)));
		LeaderPlayerIdInternal = playerId;
	}

	public void SetCurrentEditPosition(int position)
	{
		CurrentEditPosition = position;
	}

	public bool IsInBattleTeam(int roleConfigId, bool isOwnRoleOnly = false)
	{
		int? id = PlayerInfoModel.Instance.GetId();
		foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
		{
			BattleRoleData roleData = value.RoleData;
			if (roleData != null && (!isOwnRoleOnly || roleData.PlayerId == id) && roleData.ConfigId == roleConfigId)
			{
				return true;
			}
		}
		return false;
	}

	public BattleRoleSlotData? GetSlotDataByConfigId(int roleConfigId)
	{
		foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
		{
			BattleRoleData? roleData = value.RoleData;
			if (roleData != null && roleData.ConfigId == roleConfigId)
			{
				return value;
			}
		}
		return null;
	}

	public int GetPlayerRoleNumber(int? playerId)
	{
		int num = 0;
		foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
		{
			BattleRoleData? roleData = value.RoleData;
			if ((roleData != null) ? (roleData.PlayerId == playerId) : (!playerId.HasValue))
			{
				num++;
			}
		}
		return num;
	}

	public bool HasSameConfigIdInAnyOwnRoleSlot(int configId)
	{
		foreach (BattleRoleData allSelfRoleDatum in GetAllSelfRoleData())
		{
			if (allSelfRoleDatum.ConfigId == configId)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsRoleConflict(int playerId, int roleId)
	{
		foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
		{
			BattleRoleData roleData = value.RoleData;
			if (roleData != null && roleData.PlayerId != playerId && roleData.ConfigId == roleId)
			{
				return true;
			}
		}
		return false;
	}

	public int GetParentRolePositionInEditBattleTeam(int roleConfigId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		if (RoleUtils.IsTrialRole(roleConfigId))
		{
			RoleInfo value = RoleConfig.Instance.GetRoleConfig(roleConfigId).Value;
			int id = value.Id;
			return GetSlotDataByConfigId(id)?.Position ?? (-1);
		}
		foreach (BattleRoleSlotData value2 in RoleSlotDataMap.Values)
		{
			Nullable val = value2.RoleData?.TrialRoleConfig;
			if (val.HasValue)
			{
				TrialRoleInfo valueOrDefault = val.GetValueOrDefault();
				if (valueOrDefault.ParentId == roleConfigId)
				{
					return value2.Position;
				}
			}
		}
		return -1;
	}

	public void RefreshAllEmptySlotData()
	{
		int count = RoleSlotDataMap.Count;
		for (int i = 1; i <= count; i++)
		{
			if (!RoleSlotDataMap.TryGetValue(i, out BattleRoleSlotData value) || value.RoleData != null)
			{
				continue;
			}
			for (int j = i + 1; j <= count; j++)
			{
				if (RoleSlotDataMap.TryGetValue(j, out BattleRoleSlotData value2))
				{
					BattleRoleData roleData = value2.RoleData;
					if (roleData != null)
					{
						value.SetRoleData(roleData);
						value2.ResetRoleData();
						break;
					}
				}
			}
		}
	}

	public void SetPlayerReady(int playerId, bool bReady)
	{
		foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
		{
			BattleRoleData roleData = value.RoleData;
			if (roleData != null && roleData.PlayerId == playerId)
			{
				roleData.SetReady(bReady);
				EventSystem.Instance.Emit(EEventName.OnRefreshEditBattleRoleReady, value.Position, bReady);
			}
		}
	}

	public void ChangeMainRoleData()
	{
		if (GameModeModel.Instance.IsMulti)
		{
			return;
		}
		RoleModel instance = RoleModel.Instance;
		foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
		{
			BattleRoleData roleData = value.RoleData;
			int? num = roleData?.ConfigId;
			if (num.HasValue && num != 0 && !RoleUtils.IsTrialRole(num.Value) && instance.IsMainRole(num.Value))
			{
				int? newMainRoleId = instance.GetNewMainRoleId(num.Value);
				if (newMainRoleId.HasValue && num != newMainRoleId)
				{
					roleData.ConfigId = newMainRoleId.Value;
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshBattleRoleSlot, ERefreshRoleSlotReason.ChangeMainRoleOffline);
	}

	public List<RoleDataBase> GetRoleList()
	{
		RoleModel instance = RoleModel.Instance;
		List<RoleDataBase> list = new List<RoleDataBase>();
		if (Context.HasLimitRole)
		{
			int[] currentLimitRoleIdList = Context.CurrentLimitRoleIdList;
			foreach (int id in currentLimitRoleIdList)
			{
				RoleDataBase roleDataById = instance.GetRoleDataById(id);
				if (roleDataById != null && Context.CanAddRoleToEditTeam(roleDataById.GetDataId()))
				{
					list.Add(roleDataById);
				}
			}
		}
		else
		{
			foreach (RoleDataBase value in instance.GetRoleDataMap(includeRobots: true).Values)
			{
				if (Context.CanAddRoleToEditTeam(value.GetDataId()))
				{
					list.Add(value);
				}
			}
			foreach (RoleDataBase value2 in TrialRoleInstanceMap.Values)
			{
				list.Add(value2);
			}
		}
		return FilterByCurrentGender(list);
	}

	private List<RoleDataBase> FilterByCurrentGender(List<RoleDataBase> roleDataList)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		RoleModel instance = RoleModel.Instance;
		if (CurrentGenderRoleList == null)
		{
			CurrentGenderRoleList = new List<int>();
			int sex = WorldLevelModel.Instance.Sex;
			IReadOnlyList<MainRoleConfig> mainRoleByGender = RoleConfig.Instance.GetMainRoleByGender((LoginDefine.ELoginSex)sex);
			if (mainRoleByGender != null)
			{
				foreach (MainRoleConfig item in mainRoleByGender)
				{
					MainRoleConfig current = item;
					CurrentGenderRoleList.Add(current.Id);
				}
			}
		}
		List<int> currentGenderRoleList = CurrentGenderRoleList;
		List<RoleDataBase> list = new List<RoleDataBase>();
		foreach (RoleDataBase roleData in roleDataList)
		{
			int roleId = roleData.GetRoleId();
			if (!instance.IsMainRole(roleId) || currentGenderRoleList.Contains(roleId))
			{
				list.Add(roleData);
			}
		}
		return list;
	}

	public (bool CanAdd, int LimitRoleId) GetAllRoleCanAddToTeam()
	{
		foreach (int allRoleConfigId in AllRoleConfigIdList)
		{
			if (!Context.CanAddRoleToEditTeam(allRoleConfigId))
			{
				return (CanAdd: false, LimitRoleId: allRoleConfigId);
			}
		}
		return (CanAdd: true, LimitRoleId: 0);
	}

	public void PrintRoleSlotsDebugString()
	{
		for (int i = 1; i <= 4; i++)
		{
			BattleRoleSlotData slot = GetSlot(i);
			if (slot != null)
			{
				Log instance = Log.Instance;
				string text = (slot.HasRole ? "[Formation] 槽位角色信息" : "[Formation] 槽位无角色");
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("position", i);
				buffer[1] = ("roleData", slot.RoleData);
				instance.Info((ELogModule)45, (ELogAuthor)108, text, (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	private List<BattleRoleData> GetAllSelfRoleData()
	{
		List<BattleRoleData> list = new List<BattleRoleData>();
		foreach (BattleRoleSlotData value in RoleSlotDataMap.Values)
		{
			BattleRoleData roleData = value.RoleData;
			if (roleData != null && roleData.IsSelf)
			{
				list.Add(roleData);
			}
		}
		return list;
	}

	private int ResolveParentRoleId(BattleRoleData roleData)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (RoleUtils.IsTrialRole(roleData.ConfigId))
		{
			Nullable trialRoleConfig = roleData.TrialRoleConfig;
			if (!trialRoleConfig.HasValue)
			{
				return roleData.ConfigId;
			}
			TrialRoleInfo valueOrDefault = trialRoleConfig.GetValueOrDefault();
			return valueOrDefault.ParentId;
		}
		return roleData.ConfigId;
	}

	public static BattleTeamModel GetOrCreateInstance()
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
		_Instance = new BattleTeamModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static BattleTeamModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
