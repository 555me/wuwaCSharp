using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Launcher.Platform.PlatformSdk;
using UnrealEngine;

[Model(0)]
public class OnlineModel : ModelBase
{
	private List<OnlineHallData>? StrangerWorldList;

	private List<OnlineHallData>? FriendWorldList;

	private List<OnlineHallData>? SearchResultList;

	public List<WorldTeamPlayerFightInfo> WorldTeamPlayerFightInfo = new List<WorldTeamPlayerFightInfo>();

	private WorldEnterPermission PermissionsSetting;

	private Dictionary<int, OnlineApplyData>? ApplyMap;

	private int Apply;

	private int ApplyCdTime;

	private int WorldEnterDiff;

	private int TeamOwnerId;

	private Dictionary<int, OnlineTeamData>? OnlineTeamMap;

	private readonly int OnlineTeamMaxSize = 3;

	private bool HallShowFriend;

	private bool HallShowCanJoin;

	private Dictionary<DisableOnlineSource, EDisableOnlineType>? DisableOnlineSource;

	private readonly Dictionary<int, EContinuingChallenge> ContinuingChallengeConfirmState = new Dictionary<int, EContinuingChallenge>();

	private int InitiateChallengeApplyPlayerId = -1;

	private double NextAllowInitiateTime = -1.0;

	private bool CanInitiate = true;

	private readonly Dictionary<int, EPlayerTeleportState> PlayerTeleportState = new Dictionary<int, EPlayerTeleportState>();

	public IOnlinePlayerData? CachePlayerData;

	public bool SingleTipsOpen;

	private readonly Dictionary<int, HashSet<int>> PlayerEntityDisableHandleMap = new Dictionary<int, HashSet<int>>();

	public List<OtherScenePlayerData> OtherScenePlayerDataList = new List<OtherScenePlayerData>();

	private bool IsNormalGravity = true;

	public bool HallViewIsShowSearching;

	private static OnlineModel? _Instance;

	public IReadOnlyList<OnlineHallData>? StrangerWorld => StrangerWorldList;

	public IReadOnlyList<OnlineHallData>? FriendWorld => FriendWorldList;

	public IReadOnlyList<OnlineHallData>? SearchResult => SearchResultList;

	public WorldEnterPermission CurrentPermissionsSetting
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return PermissionsSetting;
		}
	}

	public OnlineApplyData? CurrentApply
	{
		get
		{
			if (!ApplyMap.ContainsKey(Apply))
			{
				return null;
			}
			return ApplyMap[Apply];
		}
	}

	public Dictionary<int, OnlineApplyData>? CurrentApplyList => ApplyMap;

	public int ApplyCd => ApplyCdTime;

	public int EnterDiff => WorldEnterDiff;

	public int OwnerId => TeamOwnerId;

	public int TeamMaxSize => OnlineTeamMaxSize;

	public bool ShowCanJoin => HallShowCanJoin;

	public bool ShowFriend => HallShowFriend;

	public int ChallengeApplyPlayerId => InitiateChallengeApplyPlayerId;

	public double NextInitiateTime => NextAllowInitiateTime;

	public double NextInitiateLeftTime => NextAllowInitiateTime - TimeUtil.Instance.GetServerTime();

	public bool AllowInitiate => CanInitiate;

	public static OnlineModel Instance => _Instance;

	protected override bool OnInit()
	{
		StrangerWorldList = new List<OnlineHallData>();
		FriendWorldList = new List<OnlineHallData>();
		SearchResultList = new List<OnlineHallData>();
		ApplyMap = new Dictionary<int, OnlineApplyData>();
		OnlineTeamMap = new Dictionary<int, OnlineTeamData>();
		Apply = -1;
		TeamOwnerId = -1;
		ApplyCdTime = ConfigCommonParamById.GetIntConfig("apply_valid_time").Value;
		WorldEnterDiff = ConfigCommonParamById.GetIntConfig("world_level_enter_diff").Value;
		DisableOnlineSource = new Dictionary<DisableOnlineSource, EDisableOnlineType>();
		return true;
	}

	protected override bool OnClear()
	{
		if (StrangerWorldList != null)
		{
			StrangerWorldList.Clear();
			StrangerWorldList = null;
		}
		if (FriendWorldList != null)
		{
			FriendWorldList.Clear();
			FriendWorldList = null;
		}
		if (SearchResultList != null)
		{
			SearchResultList.Clear();
			SearchResultList = null;
		}
		if (ApplyMap != null)
		{
			ApplyMap.Clear();
			ApplyMap = null;
		}
		if (OnlineTeamMap != null)
		{
			OnlineTeamMap.Clear();
			OnlineTeamMap = null;
		}
		Apply = 0;
		ApplyCdTime = 0;
		WorldEnterDiff = 0;
		DisableOnlineSource?.Clear();
		DisableOnlineSource = null;
		ContinuingChallengeConfirmState.Clear();
		PlayerTeleportState.Clear();
		InitiateChallengeApplyPlayerId = -1;
		NextAllowInitiateTime = -1.0;
		CanInitiate = true;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ContinuingChallengeConfirmState.Clear();
		InitiateChallengeApplyPlayerId = -1;
		NextAllowInitiateTime = -1.0;
		CanInitiate = true;
		PlayerEntityDisableHandleMap.Clear();
		return true;
	}

	protected override bool OnChangeMode()
	{
		PlayerEntityDisableHandleMap.Clear();
		return true;
	}

	public void ClearOnlineTeamMap()
	{
		if (OnlineTeamMap != null)
		{
			OnlineTeamMap.Clear();
		}
	}

	public void SetHallShowCanJoin(bool isShow)
	{
		HallShowCanJoin = isShow;
	}

	public void SetHallShowFriend(bool isShow)
	{
		HallShowFriend = isShow;
	}

	public void SetTeamOwnerId(int teamOwnerId)
	{
		TeamOwnerId = teamOwnerId;
	}

	public void SetPermissionsSetting(WorldEnterPermission type)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		PermissionsSetting = type;
		if (GameModeModel.Instance.IsMulti && GetIsMyTeam())
		{
			EPlayStationJoinAble gameJoinTypeToPlayStationJoinType = GetGameJoinTypeToPlayStationJoinType();
			PlatformSdkNew platformSdk = PlatformSdkManagerNew.Instance.GetPlatformSdk();
			if (platformSdk != null)
			{
				platformSdk.SetPlayerSessionJoinAbleUserType((int)gameJoinTypeToPlayStationJoinType);
			}
		}
	}

	public void CleanSearchResultList()
	{
		SearchResultList?.Clear();
	}

	public void CleanFriendWorldList()
	{
		FriendWorldList?.Clear();
	}

	public void CleanStrangerWorldList()
	{
		StrangerWorldList?.Clear();
	}

	public void CleanCurrentApply()
	{
		ApplyMap.Remove(Apply);
		Apply = -1;
	}

	public void PushSearchResultList(OnlineHallData data)
	{
		SearchResultList.Add(data);
	}

	public void PushFriendWorldList(OnlineHallData data)
	{
		FriendWorldList.Add(data);
	}

	public void PushStrangerWorldList(OnlineHallData data)
	{
		StrangerWorldList.Add(data);
	}

	public void SortWorldList(bool isFriend)
	{
		if (isFriend)
		{
			FriendWorldList?.Sort(WorldListSortFunction);
		}
		else
		{
			StrangerWorldList?.Sort(WorldListSortFunction);
		}
	}

	private int WorldListSortFunction(OnlineHallData a, OnlineHallData b)
	{
		int originWorldLevel = WorldLevelModel.Instance.OriginWorldLevel;
		if ((a.PlayerOriginWorldLevel > originWorldLevel && b.PlayerOriginWorldLevel > originWorldLevel) || (a.PlayerOriginWorldLevel <= originWorldLevel && b.PlayerOriginWorldLevel <= originWorldLevel))
		{
			return b.PlayerLastOfflineTime.CompareTo(a.PlayerLastOfflineTime);
		}
		return a.PlayerOriginWorldLevel - b.PlayerOriginWorldLevel;
	}

	public void PushCurrentApplyList(OnlineApplyData data)
	{
		ApplyMap[data.PlayerId] = data;
		if (Apply == -1)
		{
			Apply = data.PlayerId;
		}
	}

	public void PushCurrentTeamList(OnlineTeamData data)
	{
		OnlineTeamMap[data.PlayerId] = data;
		KuroSdkModel.Instance.RefreshPlayerChatPermissionByPlayerDetails(data.PlayerDetails);
	}

	public void DeleteCurrentApplyListById(int id)
	{
		ApplyMap.Remove(id);
		if (ApplyMap.Count < 1)
		{
			Apply = -1;
			return;
		}
		double num = ApplyCdTime;
		foreach (KeyValuePair<int, OnlineApplyData> item in ApplyMap)
		{
			OnlineApplyData value = item.Value;
			if (value.ApplyTimeLeftTime <= num)
			{
				num = value.ApplyTimeLeftTime;
				Apply = item.Key;
			}
		}
	}

	public void DeleteCurrentTeamListById(int id)
	{
		OnlineTeamMap.Remove(id);
	}

	public void ResetTeamDataPlayer(int deletePlayerNumber)
	{
		foreach (KeyValuePair<int, OnlineTeamData> item in OnlineTeamMap)
		{
			OnlineTeamData value = item.Value;
			if (value.PlayerNumber > deletePlayerNumber)
			{
				value.PlayerNumber--;
			}
		}
	}

	public OnlineApplyData? GetCurrentApplyListById(int id)
	{
		if (!ApplyMap.ContainsKey(id))
		{
			return null;
		}
		return ApplyMap[id];
	}

	public OnlineTeamData? GetCurrentTeamListById(int id)
	{
		if (!OnlineTeamMap.ContainsKey(id))
		{
			return null;
		}
		return OnlineTeamMap[id];
	}

	public OnlineApplyData[] GetCurrentApplyList()
	{
		List<OnlineApplyData> list = new List<OnlineApplyData>();
		foreach (KeyValuePair<int, OnlineApplyData> item in ApplyMap)
		{
			if (item.Key > 0)
			{
				list.Add(item.Value);
			}
		}
		list.Sort((OnlineApplyData a, OnlineApplyData b) => a.ApplyTimeLeftTime.CompareTo(b.ApplyTimeLeftTime));
		return list.ToArray();
	}

	public int GetCurrentApplySize()
	{
		return ApplyMap.Count;
	}

	public int GetCurrentTeamSize()
	{
		return OnlineTeamMap.Count;
	}

	public bool GetIsTeamModel()
	{
		return TeamOwnerId != -1;
	}

	public bool GetIsMyTeam()
	{
		return OwnerId == PlayerInfoModel.Instance.GetId();
	}

	public bool GetExistOnlineTeam()
	{
		return OwnerId != -1;
	}

	public List<OnlineHallData> GetCanJoinFormStranger()
	{
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		List<OnlineHallData> list = new List<OnlineHallData>();
		foreach (OnlineHallData strangerWorld in StrangerWorldList)
		{
			if (strangerWorld.WorldLevel <= curWorldLevel + EnterDiff)
			{
				list.Add(strangerWorld);
			}
		}
		return list;
	}

	public List<OnlineHallData> GetCanJoinFormFriend()
	{
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		List<OnlineHallData> list = new List<OnlineHallData>();
		foreach (OnlineHallData friendWorld in FriendWorldList)
		{
			if (CanJoinOtherWorld(curWorldLevel, friendWorld.WorldLevel))
			{
				list.Add(friendWorld);
			}
		}
		return list;
	}

	public bool CanJoinOtherWorld(int myWorldLevel, int otherWorldLevel)
	{
		return myWorldLevel + EnterDiff >= otherWorldLevel;
	}

	public List<OnlineTeamData> GetTeamList()
	{
		List<OnlineTeamData> list = new List<OnlineTeamData>();
		foreach (KeyValuePair<int, OnlineTeamData> item in OnlineTeamMap)
		{
			list.Add(item.Value);
		}
		list.Sort((OnlineTeamData a, OnlineTeamData b) => a.PlayerNumber - b.PlayerNumber);
		return list;
	}

	public void DisableOnline(EDisableOnlineType type, bool enable, int treeId = 0, int nodeId = 0)
	{
		if (DisableOnlineSource == null)
		{
			return;
		}
		if (enable)
		{
			bool flag = false;
			foreach (KeyValuePair<DisableOnlineSource, EDisableOnlineType> item in DisableOnlineSource)
			{
				DisableOnlineSource key = item.Key;
				if (key.TreeId == treeId && key.NodeId == nodeId && key.Type == type)
				{
					DisableOnlineSource[key] = type;
					flag = true;
				}
			}
			if (!flag)
			{
				DisableOnlineSource key2 = new DisableOnlineSource
				{
					Type = type,
					TreeId = treeId,
					NodeId = nodeId
				};
				DisableOnlineSource[key2] = type;
			}
		}
		else
		{
			List<DisableOnlineSource> list = new List<DisableOnlineSource>();
			foreach (KeyValuePair<DisableOnlineSource, EDisableOnlineType> item2 in DisableOnlineSource)
			{
				DisableOnlineSource key3 = item2.Key;
				if (key3.TreeId == treeId && key3.NodeId == nodeId && key3.Type == type)
				{
					list.Add(key3);
				}
			}
			foreach (DisableOnlineSource item3 in list)
			{
				DisableOnlineSource.Remove(item3);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnlineDisableStateChange);
	}

	public bool IsOnlineDisabled()
	{
		if (DisableOnlineSource != null)
		{
			return DisableOnlineSource.Count > 0;
		}
		return false;
	}

	public IReadOnlyDictionary<DisableOnlineSource, EDisableOnlineType>? GetOnlineDisabledSource()
	{
		return DisableOnlineSource;
	}

	public void ClearWorldTeamPlayerFightInfo()
	{
		WorldTeamPlayerFightInfo.Clear();
	}

	public void DeleteWorldTeamPlayerFightInfo(int playerId)
	{
		for (int num = WorldTeamPlayerFightInfo.Count - 1; num >= 0; num--)
		{
			if (WorldTeamPlayerFightInfo[num].PlayerId == playerId)
			{
				WorldTeamPlayerFightInfo.RemoveAt(num);
			}
		}
	}

	public void PushWorldTeamPlayerFightInfo(WorldTeamPlayerFightInfo playerInfo)
	{
		WorldTeamPlayerFightInfo.Add(playerInfo);
	}

	public WorldTeamPlayerFightInfo? GetWorldTeamPlayerFightInfo(int playerId)
	{
		foreach (WorldTeamPlayerFightInfo item in WorldTeamPlayerFightInfo)
		{
			if (item.PlayerId == playerId)
			{
				return item;
			}
		}
		return null;
	}

	public int[] GetAllWorldTeamPlayer()
	{
		int[] array = new int[WorldTeamPlayerFightInfo.Count];
		for (int i = 0; i < WorldTeamPlayerFightInfo.Count; i++)
		{
			array[i] = WorldTeamPlayerFightInfo[i].PlayerId;
		}
		return array;
	}

	public int GetAllWorldTeamPlayerLength()
	{
		return WorldTeamPlayerFightInfo.Count;
	}

	public void RefreshWorldTeamRoleInfo(IList<PlayerFightFormations> playersFormations)
	{
		foreach (PlayerFightFormations playersFormation in playersFormations)
		{
			WorldTeamPlayerFightInfo worldTeamPlayerFightInfo = GetWorldTeamPlayerFightInfo(playersFormation.PlayerId);
			if (worldTeamPlayerFightInfo == null)
			{
				continue;
			}
			foreach (FightFormationNotifyInfo formation in playersFormation.Formations)
			{
				if (formation.FormationId != -1)
				{
					continue;
				}
				List<WorldTeamRoleInfo> list = new List<WorldTeamRoleInfo>();
				foreach (FormationRoleInfo roleInfo in formation.RoleInfos)
				{
					list.Add(new WorldTeamRoleInfo(roleInfo.RoleId, roleInfo.RoleSkinId, roleInfo.Level));
				}
				worldTeamPlayerFightInfo.RoleInfos = list;
			}
		}
	}

	public void ResetContinuingChallengeConfirmState()
	{
		ContinuingChallengeConfirmState.Clear();
		foreach (ScenePlayerData allScenePlayer in CreatureModel.Instance.GetAllScenePlayers())
		{
			int playerId = allScenePlayer.GetPlayerId();
			ContinuingChallengeConfirmState[playerId] = EContinuingChallenge.Pending;
		}
	}

	public void SetContinuingChallengeConfirmState(int playerId, EContinuingChallenge bConfirm)
	{
		ContinuingChallengeConfirmState[playerId] = bConfirm;
	}

	public EContinuingChallenge? GetContinuingChallengeConfirmState(int playerId)
	{
		if (!ContinuingChallengeConfirmState.ContainsKey(playerId))
		{
			return null;
		}
		return ContinuingChallengeConfirmState[playerId];
	}

	public void SetChallengeApplyPlayerId(int playerId)
	{
		InitiateChallengeApplyPlayerId = playerId;
	}

	public void RefreshInitiateTime()
	{
		NextAllowInitiateTime = TimeUtil.Instance.GetServerTime() + (double)ApplyCd;
	}

	public void SetAllowInitiate(bool allow)
	{
		CanInitiate = allow;
	}

	public void SetPlayerTeleportState(int playerId, EPlayerTeleportState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		PlayerTeleportState[playerId] = state;
	}

	public Nullable GetPlayerTeleportState(int playerId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (!PlayerTeleportState.ContainsKey(playerId))
		{
			return null;
		}
		return PlayerTeleportState[playerId];
	}

	public void DeletePlayerTeleportState(int playerId)
	{
		PlayerTeleportState.Remove(playerId);
	}

	public void ClearPlayerTeleportState()
	{
		PlayerTeleportState.Clear();
	}

	public void SetRoleActivated(int playerId, bool bActivated)
	{
		HashSet<int> hashSet = (PlayerEntityDisableHandleMap.ContainsKey(playerId) ? PlayerEntityDisableHandleMap[playerId] : null);
		if (bActivated)
		{
			if (hashSet == null)
			{
				return;
			}
			foreach (int item in hashSet)
			{
				WorldEntity worldEntity = CreatureModel.Instance.GetEntityById(item)?.Entity;
				if (worldEntity != null && ((ObjectBase)worldEntity).Valid)
				{
					((Entity)worldEntity).EnableByKey((EEntityDisableKey)0, true);
				}
			}
			PlayerEntityDisableHandleMap.Remove(playerId);
			return;
		}
		Entity val = null;
		SceneTeamItem teamItem = SceneTeamModel.Instance.GetTeamItem(playerId, new GetTeamItemOptions
		{
			ParamType = ETeamParamType.PlayerId,
			IsControl = true
		});
		if (teamItem != null)
		{
			val = (Entity)(object)CreatureModel.Instance.GetEntity(teamItem.GetCreatureDataId())?.Entity;
		}
		if (val != null && ((ObjectBase)val).Valid)
		{
			if (hashSet == null)
			{
				hashSet = new HashSet<int>();
				PlayerEntityDisableHandleMap[playerId] = hashSet;
			}
			if (!hashSet.Contains(((ObjectBase)val).Id))
			{
				val.DisableByKey((EEntityDisableKey)0, true);
				hashSet.Add(((ObjectBase)val).Id);
			}
		}
	}

	public void RemovePlayerDisableHandles(int playerId)
	{
		PlayerEntityDisableHandleMap.Remove(playerId);
	}

	public EPlayStationJoinAble GetGameJoinTypeToPlayStationJoinType()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected I4, but got Unknown
		WorldEnterPermission currentPermissionsSetting = Instance.CurrentPermissionsSetting;
		EPlayStationJoinAble ePlayStationJoinAble = EPlayStationJoinAble.NotSet;
		switch ((int)currentPermissionsSetting)
		{
		case 0:
		case 1:
			return EPlayStationJoinAble.Anyone;
		case 3:
			return EPlayStationJoinAble.Friends;
		case 2:
			return EPlayStationJoinAble.NoOne;
		default:
			return EPlayStationJoinAble.NotSet;
		}
	}

	public void ClearOtherScenePlayerDataList()
	{
		OtherScenePlayerDataList.Clear();
	}

	public void DeleteOtherScenePlayerDataList(int playerId)
	{
		List<OtherScenePlayerData> list = new List<OtherScenePlayerData>();
		foreach (OtherScenePlayerData otherScenePlayerData in OtherScenePlayerDataList)
		{
			if (otherScenePlayerData.PlayerId != playerId)
			{
				list.Add(otherScenePlayerData);
			}
		}
		OtherScenePlayerDataList = list;
	}

	public void PushOtherScenePlayerDataList(OtherScenePlayerData playerInfo)
	{
		OtherScenePlayerDataList.Add(playerInfo);
		EventSystem.Instance.Emit(EEventName.ScenePlayerChanged);
	}

	public OtherScenePlayerData? GetOtherScenePlayerDataByPlayerId(int playerId)
	{
		foreach (OtherScenePlayerData otherScenePlayerData in OtherScenePlayerDataList)
		{
			if (otherScenePlayerData.PlayerId == playerId)
			{
				return otherScenePlayerData;
			}
		}
		return null;
	}

	public void SetPlayerGravityIsNormal(IVector? gravity)
	{
		if (gravity == null)
		{
			IsNormalGravity = true;
		}
		else if (((IVector2D)gravity).X != 0.0 || ((IVector2D)gravity).Y != 0.0 || gravity.Z != -1.0)
		{
			IsNormalGravity = false;
		}
		else
		{
			IsNormalGravity = true;
		}
		DisableOnline(EDisableOnlineType.Gravity, !IsNormalGravity);
	}

	public string GetMultiInstanceRecommendLevelText(int instanceDungeonId)
	{
		string result = "";
		int ownerId = OwnerId;
		int worldLevel = GetCurrentTeamListById(ownerId).WorldLevel;
		int recommendLevel = InstanceDungeonConfig.Instance.GetRecommendLevel(instanceDungeonId, worldLevel);
		if (recommendLevel > 0)
		{
			result = "-" + StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("RecommendLevel", (string)null) ?? "", new string[1] { recommendLevel.ToString() });
		}
		return result;
	}

	public static OnlineModel GetOrCreateInstance()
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
		_Instance = new OnlineModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static OnlineModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
