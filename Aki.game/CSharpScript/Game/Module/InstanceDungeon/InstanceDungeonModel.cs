using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.InstanceDungeon.Define;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Module.InstanceDungeon;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.InstanceDungeon;

public class InstanceDungeonModel : ModelBase
{
	private const int MATCHINGTEAMSIZE = 3;

	private int InstanceId;

	private MatchTeamInfo? MatchTeamInfo;

	private readonly Dictionary<int, bool> MatchingTeamConfirmState = new Dictionary<int, bool>();

	private readonly List<PrewarFormationData> PrewarFormationDataList = new List<PrewarFormationData>();

	private readonly Dictionary<int, bool> PrewarPlayerReadyState = new Dictionary<int, bool>();

	private List<InstanceBeInviteData>? InstanceBeInviteDataList;

	private readonly Dictionary<int, long> InviteCdMap = new Dictionary<int, long>();

	public EInstanceFinishState InstanceFinishSuccess;

	public bool InstanceRewardHaveTake;

	private InstanceDungeonInfo? InstanceDungeonInfo;

	private string? InstanceDungeonName;

	public bool? CurrentInstanceIsFinish = false;

	public bool HidePowerLackConfirmBox;

	public EnterInstContext InstanceEnterContentText = new EnterInstContext();

	public List<int> TrialRoleDungeonWhiteList = new List<int>();

	private readonly HashSet<int> InstanceIdsWithSaveData = new HashSet<int>();

	private static InstanceDungeonModel? _Instance;

	public bool InstanceContinue { get; set; }

	public int FormationAverageRoleLevel
	{
		get
		{
			int num = 0;
			List<BattleRoleSlotData> allSlots = BattleTeamModel.Instance.GetAllSlots();
			if (allSlots == null)
			{
				return 0;
			}
			int num2 = 0;
			foreach (BattleRoleSlotData item in allSlots)
			{
				if (item.RoleData != null)
				{
					num += item.RoleData?.Level ?? 0;
					num2++;
				}
			}
			if (num2 == 0)
			{
				return 0;
			}
			return num / num2;
		}
	}

	public List<int>? LastEnterRoleList { get; set; }

	public static InstanceDungeonModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		InstanceDungeonInfo?.SetTrack(value: false);
		ResetInstanceRoundState();
		ClearInstanceDungeonInfo();
		return true;
	}

	internal void ResetInstanceRoundState()
	{
		InstanceFinishSuccess = EInstanceFinishState.UnFinish;
		InstanceRewardHaveTake = false;
	}

	public int GetInstanceId()
	{
		return InstanceId;
	}

	public void SetInstanceId(int instanceId)
	{
		InstanceId = instanceId;
	}

	public void SetMatchTeamInfo(MatchTeamInfo matchTeamInfo)
	{
		MatchTeamInfo = matchTeamInfo;
	}

	public MatchTeamInfo? GetMatchTeamInfo()
	{
		return MatchTeamInfo;
	}

	public void SetMatchTeamHost(int id)
	{
		MatchTeamInfo.HostId = id;
	}

	public void SetMatchTeamState(MatchTeamState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		MatchTeamInfo.TeamState = state;
	}

	public string? GetMatchTeamName(int playerId)
	{
		foreach (MatchPlayerInfo playerInfo in MatchTeamInfo.PlayerInfos)
		{
			if (playerInfo.PlayerId == playerId)
			{
				return playerInfo.PlayerName;
			}
		}
		Log.Instance.Error((ELogModule)103, (ELogAuthor)5, "获取匹配副本队伍队员信息失败", new ReadOnlySpan<(string, object)>(("队员Id", (object)playerId)));
		return null;
	}

	public string? GetMatchTeamOnlineId(int playerId)
	{
		foreach (MatchPlayerInfo playerInfo in MatchTeamInfo.PlayerInfos)
		{
			if (playerInfo.PlayerId == playerId)
			{
				if (Info.Instance.IsPs5Platform())
				{
					return playerInfo.PsnOnlineId;
				}
				return playerInfo.XboxOnlineId;
			}
		}
		Log.Instance.Error((ELogModule)103, (ELogAuthor)5, "获取匹配副本队伍队员信息失败", new ReadOnlySpan<(string, object)>(("队员Id", (object)playerId)));
		return null;
	}

	public List<int> GetMatchTeamRoleCfgId(int playerId)
	{
		List<int> list = new List<int>();
		foreach (MatchPlayerInfo playerInfo in MatchTeamInfo.PlayerInfos)
		{
			if (playerInfo.PlayerId != playerId)
			{
				continue;
			}
			foreach (MatchRoleInfo item in playerInfo.RoleInfo)
			{
				list.Add(item.RoleId);
			}
		}
		return list;
	}

	public bool IsMatchTeamHost()
	{
		int playerId = CreatureModel.Instance.GetPlayerId();
		MatchTeamInfo? matchTeamInfo = MatchTeamInfo;
		return playerId == ((matchTeamInfo != null) ? new int?(matchTeamInfo.HostId) : ((int?)null));
	}

	public bool IsTeamNotFull()
	{
		return GetTeamSize() < 3;
	}

	public int GetNeedMatchSize()
	{
		return 3 - GetTeamSize();
	}

	private int GetTeamSize()
	{
		RepeatedField<MatchPlayerInfo> playerInfos = MatchTeamInfo.PlayerInfos;
		if (!GameModeModel.Instance.IsMulti)
		{
			return playerInfos.Count;
		}
		int[] allWorldTeamPlayer = OnlineModel.Instance.GetAllWorldTeamPlayer();
		int num = playerInfos.Count + allWorldTeamPlayer.Length;
		int[] array = allWorldTeamPlayer;
		foreach (int num2 in array)
		{
			foreach (MatchPlayerInfo item in playerInfos)
			{
				if (num2 == item.PlayerId)
				{
					num--;
				}
			}
		}
		return num;
	}

	public bool IsAllPlayerInMatchTeam()
	{
		if (!GameModeModel.Instance.IsMulti)
		{
			return true;
		}
		List<int> list = new List<int>();
		foreach (MatchPlayerInfo playerInfo in MatchTeamInfo.PlayerInfos)
		{
			list.Add(playerInfo.PlayerId);
		}
		int[] allWorldTeamPlayer = OnlineModel.Instance.GetAllWorldTeamPlayer();
		bool result = true;
		int[] array = allWorldTeamPlayer;
		foreach (int item in array)
		{
			if (!list.Contains(item))
			{
				result = false;
			}
		}
		return result;
	}

	public void InitMatchingTeamConfirmReadyState(RepeatedField<MatchPlayerInfo> players)
	{
		foreach (MatchPlayerInfo player in players)
		{
			MatchingTeamConfirmState[player.PlayerId] = player.IsConfirm;
			PrewarPlayerReadyState[player.PlayerId] = player.IsReady;
			foreach (PrewarFormationData prewarFormationData in PrewarFormationDataList)
			{
				if (prewarFormationData.GetPlayerId() == player.PlayerId)
				{
					prewarFormationData.SetIsReady(player.IsReady);
				}
			}
		}
	}

	public void SetMatchingPlayerConfirmState(int playerId, bool confirm)
	{
		MatchingTeamConfirmState[playerId] = confirm;
	}

	public bool? GetMatchingPlayerConfirmStateByPlayerId(int playerId)
	{
		if (MatchingTeamConfirmState.TryGetValue(playerId, out var value))
		{
			return value;
		}
		return null;
	}

	public bool GetMatchingTeamReady()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Invalid comparison between Unknown and I4
		return (int)MatchTeamInfo.TeamState == 1;
	}

	public EMatchPlayerUiState GetPlayerUiState(int playerId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		foreach (MatchPlayerInfo playerInfo in MatchTeamInfo.PlayerInfos)
		{
			if (playerInfo.PlayerId == playerId)
			{
				return playerInfo.MatchUiState;
			}
		}
		return (EMatchPlayerUiState)0;
	}

	public void SetPlayerUiState(int playerId, EMatchPlayerUiState uiState)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		foreach (MatchPlayerInfo playerInfo in MatchTeamInfo.PlayerInfos)
		{
			if (playerInfo.PlayerId == playerId)
			{
				playerInfo.MatchUiState = uiState;
			}
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshPlayerUiState, playerId);
	}

	public void SetPrewarPlayerReadyState(int playerId, bool ready)
	{
		PrewarPlayerReadyState[playerId] = ready;
		foreach (PrewarFormationData prewarFormationData in PrewarFormationDataList)
		{
			if (prewarFormationData.GetPlayerId() == playerId)
			{
				prewarFormationData.SetIsReady(ready);
			}
		}
	}

	public void RemovePrewarPlayerReadyState(int playerId)
	{
		PrewarPlayerReadyState.Remove(playerId);
	}

	public void ClearPrewarPlayerReadyState()
	{
		PrewarPlayerReadyState.Clear();
	}

	public void RemoveMatchingTeamConfirmState(int playerId)
	{
		MatchingTeamConfirmState.Remove(playerId);
	}

	public void ClearMatchingTeamConfirmState()
	{
		MatchingTeamConfirmState.Clear();
	}

	public bool GetPrewarPlayerReadyState(int playerId)
	{
		if (PrewarPlayerReadyState.TryGetValue(playerId, out var value) && value)
		{
			return value;
		}
		return false;
	}

	private void ParseMatchRoleInfo(PrewarFormationData data, MatchRoleInfo info)
	{
		data.SetLevel(info.RoleLevel);
		data.SetConfigId(info.RoleId);
		data.SetSkinId(info.RoleSkinId);
		data.SetMultiSkillBranchId(info.SkillBranchId);
	}

	public void SetPrewarFormationDataList()
	{
		ClearPrewarData();
		MatchTeamInfo matchTeamInfo = GetMatchTeamInfo();
		if (matchTeamInfo == null)
		{
			return;
		}
		foreach (MatchPlayerInfo playerInfo in matchTeamInfo.PlayerInfos)
		{
			foreach (MatchRoleInfo item in playerInfo.RoleInfo)
			{
				PrewarFormationData prewarFormationData = new PrewarFormationData();
				prewarFormationData.SetPlayerId(playerInfo.PlayerId);
				prewarFormationData.SetIsReady(GetPrewarPlayerReadyState(playerInfo.PlayerId));
				prewarFormationData.SetLife(1);
				prewarFormationData.SetMaxLife(1);
				ParseMatchRoleInfo(prewarFormationData, item);
				PrewarFormationDataList.Add(prewarFormationData);
			}
		}
		SortPrewarFormationData();
	}

	public void AddPrewarFormationDataByPlayerInfo(MatchPlayerInfo playerInfo, bool bChangeTeamInfo = true)
	{
		if (bChangeTeamInfo)
		{
			MatchTeamInfo.PlayerInfos.Add(playerInfo);
		}
		foreach (MatchRoleInfo item in playerInfo.RoleInfo)
		{
			PrewarFormationData prewarFormationData = new PrewarFormationData();
			prewarFormationData.SetPlayerId(playerInfo.PlayerId);
			prewarFormationData.SetIsReady(GetPrewarPlayerReadyState(playerInfo.PlayerId));
			prewarFormationData.SetLife(1);
			prewarFormationData.SetMaxLife(1);
			ParseMatchRoleInfo(prewarFormationData, item);
			PrewarFormationDataList.Add(prewarFormationData);
		}
		SortPrewarFormationData();
	}

	private void SortPrewarFormationData()
	{
		int hostId = GetMatchTeamInfo().HostId;
		int num = 1;
		int num2 = 1;
		foreach (PrewarFormationData prewarFormationData in PrewarFormationDataList)
		{
			if (prewarFormationData.GetPlayerId() == hostId)
			{
				prewarFormationData.SetIndex(num++);
				prewarFormationData.SetOnlineNumber(num2);
			}
		}
		num2++;
		foreach (PrewarFormationData prewarFormationData2 in PrewarFormationDataList)
		{
			if (prewarFormationData2.GetPlayerId() != hostId)
			{
				prewarFormationData2.SetIndex(num++);
				prewarFormationData2.SetOnlineNumber(num2++);
			}
		}
		PrewarFormationDataList.Sort((PrewarFormationData a, PrewarFormationData b) => a.GetIndex() - b.GetIndex());
	}

	public void SetMatchTeamInfoPlayerRole(int playerId, RepeatedField<MatchRoleInfo> roleInfos)
	{
		foreach (MatchPlayerInfo playerInfo in MatchTeamInfo.PlayerInfos)
		{
			if (playerInfo.PlayerId == playerId)
			{
				int count = playerInfo.RoleInfo.Count;
				int count2 = roleInfos.Count;
				playerInfo.RoleInfo.Clear();
				playerInfo.RoleInfo.AddRange((IEnumerable<MatchRoleInfo>)roleInfos);
				if (count == count2)
				{
					ChangePrewarFormationDataRole(playerInfo);
				}
				if (count < count2)
				{
					ResetPrewarFormationDataByPlayer(playerId);
					AddPrewarFormationDataByPlayerInfo(playerInfo, bChangeTeamInfo: false);
				}
				if (count > count2)
				{
					RemovePrewarFormationDataByPlayerInfo(playerInfo);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.PrewarFormationChanged);
	}

	public IReadOnlyList<PrewarFormationData> GetPrewarFormationDataList()
	{
		return PrewarFormationDataList;
	}

	public bool RemovePrewarFormationDataByPlayer(int playerId)
	{
		bool result = false;
		for (int num = PrewarFormationDataList.Count - 1; num >= 0; num--)
		{
			if (PrewarFormationDataList[num].GetPlayerId() == playerId)
			{
				result = true;
				PrewarFormationDataList.RemoveAt(num);
				RemovePrewarPlayerReadyState(playerId);
				RemoveMatchingTeamConfirmState(playerId);
			}
		}
		for (int num2 = MatchTeamInfo.PlayerInfos.Count - 1; num2 >= 0; num2--)
		{
			MatchPlayerInfo val = MatchTeamInfo.PlayerInfos[num2];
			if (val != null && val.PlayerId == playerId)
			{
				result = true;
				MatchTeamInfo.PlayerInfos.RemoveAt(num2);
			}
		}
		SortPrewarFormationData();
		return result;
	}

	private void ChangePrewarFormationDataRole(MatchPlayerInfo playerInfo)
	{
		int count = PrewarFormationDataList.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			PrewarFormationData prewarFormationData = PrewarFormationDataList[i];
			if (playerInfo.PlayerId == prewarFormationData.GetPlayerId())
			{
				MatchRoleInfo info = playerInfo.RoleInfo[num++];
				ParseMatchRoleInfo(prewarFormationData, info);
			}
		}
	}

	private void RemovePrewarFormationDataByPlayerInfo(MatchPlayerInfo playerInfo)
	{
		int playerId = playerInfo.PlayerId;
		RepeatedField<MatchRoleInfo> roleInfo = playerInfo.RoleInfo;
		for (int num = PrewarFormationDataList.Count - 1; num >= 0; num--)
		{
			PrewarFormationData prewarFormationData = PrewarFormationDataList[num];
			if (prewarFormationData.GetPlayerId() == playerId)
			{
				bool flag = false;
				foreach (MatchRoleInfo item in roleInfo)
				{
					if (item.RoleId == prewarFormationData.GetConfigId())
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					PrewarFormationDataList.RemoveAt(num);
				}
			}
		}
		SortPrewarFormationData();
	}

	private void ResetPrewarFormationDataByPlayer(int playerId)
	{
		for (int num = PrewarFormationDataList.Count - 1; num >= 0; num--)
		{
			if (PrewarFormationDataList[num].GetPlayerId() == playerId)
			{
				PrewarFormationDataList.RemoveAt(num);
			}
		}
	}

	public bool IsInPrewarFormation(int playerId)
	{
		foreach (PrewarFormationData prewarFormationData in PrewarFormationDataList)
		{
			if (prewarFormationData.GetPlayerId() == playerId)
			{
				return true;
			}
		}
		return false;
	}

	public void ClearPrewarData()
	{
		PrewarFormationDataList.Clear();
	}

	public int MatchingPlayerCount()
	{
		return MatchingTeamConfirmState.Count;
	}

	public bool CheckPrewarFormationAverageLowLevel(int instanceId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = InstanceDungeonConfig.Instance.GetConfig(instanceId).Value;
		int fightFormationId = value.FightFormationId;
		if (fightFormationId != 0)
		{
			FightFormation value2 = FormationConfig.Instance.GetFightFormationConfig(fightFormationId).Value;
			if (value2.AutoRoleLength > 0 && value2.TrialRoleLength > 0)
			{
				return false;
			}
		}
		int formationAverageRoleLevel = FormationAverageRoleLevel;
		var (flag, activityType) = ActivityModel.Instance.CheckActivityLevelBelongToType(instanceId);
		if (flag)
		{
			return formationAverageRoleLevel < ActivityModel.Instance.GetActivityLevelRecommendLevel(instanceId, WorldLevelModel.Instance.CurWorldLevel, activityType);
		}
		return formationAverageRoleLevel < InstanceDungeonConfig.Instance.GetRecommendLevel(instanceId, WorldLevelModel.Instance.CurWorldLevel);
	}

	public List<InstanceBeInviteData>? GetInstanceBeInviteDataList()
	{
		return InstanceBeInviteDataList;
	}

	public void AddInstanceBeInviteData(InstanceBeInviteData? data)
	{
		if (data != null)
		{
			if (InstanceBeInviteDataList == null)
			{
				InstanceBeInviteDataList = new List<InstanceBeInviteData>();
			}
			else
			{
				RemoveInstanceBeInviteData(data.GetPlayerId());
			}
			InstanceBeInviteDataList.Add(data);
		}
	}

	public bool RemoveInstanceBeInviteData(int playerId)
	{
		for (int i = 0; i < InstanceBeInviteDataList.Count; i++)
		{
			if (InstanceBeInviteDataList[i].GetPlayerId() == playerId)
			{
				InstanceBeInviteDataList.RemoveAt(i);
				return true;
			}
		}
		return false;
	}

	public long GetInvitePlayerCd(int playerId)
	{
		if (InviteCdMap.TryGetValue(playerId, out var value) && value != 0L)
		{
			return value;
		}
		return 0L;
	}

	public void SetInvitePlayerCd(int playerId, long value)
	{
		InviteCdMap[playerId] = value;
	}

	public InstanceDungeonInfo CreateInstanceInfo(int id)
	{
		InstanceDungeonInfo = new InstanceDungeonInfo(id);
		InstanceDungeonInfo.InitConfig();
		return InstanceDungeonInfo;
	}

	public void ClearInstanceDungeonInfo()
	{
		if (InstanceDungeonInfo != null)
		{
			InstanceDungeonInfo? instanceDungeonInfo = InstanceDungeonInfo;
			InstanceDungeonInfo = null;
			instanceDungeonInfo.Destroy();
		}
	}

	public InstanceDungeonInfo? GetInstanceDungeonInfo()
	{
		return InstanceDungeonInfo;
	}

	public void ResetData()
	{
		ClearPrewarData();
		ClearPrewarPlayerReadyState();
		ClearMatchingTeamConfirmState();
		MatchTeamInfo = null;
	}

	public void SetInstanceDungeonName(string name)
	{
		InstanceDungeonName = name;
	}

	public string? GetInstanceDungeonName()
	{
		return InstanceDungeonName;
	}

	public void ConstructCurrentDungeonAreaName()
	{
		InstanceDungeonName = null;
		if (TowerModel.Instance.CheckInTower())
		{
			SetInstanceDungeonName(TowerModel.Instance.GetCurrentFloorName());
		}
	}

	public void ClearInstanceEnterContentText()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		InstanceEnterContentText = new EnterInstContext();
	}

	public IInstanceDungeonExitConfirmBoxData ParseExitDungeonConfirmData(InstanceDungeon dungeonConfig)
	{
		Span<int> exitDungeonConfirmIdBytes = dungeonConfig.GetExitDungeonConfirmIdBytes();
		return new InstanceDungeonExitConfirmBoxData
		{
			ParseRuleType = ((dungeonConfig.ExitDungeonConfirmIdLength > 0) ? ((EInstanceDungeonExitConfirmBoxParseRule)exitDungeonConfirmIdBytes[0]) : EInstanceDungeonExitConfirmBoxParseRule.ConfirmBox),
			UnfinishedBoxId = ((dungeonConfig.ExitDungeonConfirmIdLength > 1) ? new int?(exitDungeonConfirmIdBytes[1]) : ((int?)null)),
			FinishBoxId = ((dungeonConfig.ExitDungeonConfirmIdLength > 2) ? new int?(exitDungeonConfirmIdBytes[2]) : ((int?)null)),
			UnfinishedTelBoxId = ((dungeonConfig.ExitDungeonConfirmIdLength > 3) ? new int?(exitDungeonConfirmIdBytes[3]) : ((int?)null)),
			FinishTelBoxId = ((dungeonConfig.ExitDungeonConfirmIdLength > 4) ? new int?(exitDungeonConfirmIdBytes[4]) : ((int?)null))
		};
	}

	public IInstanceDungeonExitConfirmBoxData GetCurrentDungeonExitConfirmData()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Invalid comparison between Unknown and I4
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Invalid comparison between Unknown and I4
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Invalid comparison between Unknown and I4
		IInstanceDungeonExitConfirmBoxData instanceDungeonExitConfirmBoxData = ParseExitDungeonConfirmData(GameModeModel.Instance.InstanceDungeon.Value);
		InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
		int id = value.Id;
		value = GameModeModel.Instance.InstanceDungeon.Value;
		EDungeonSubType val = (EDungeonSubType)value.InstSubType;
		if (instanceDungeonExitConfirmBoxData.ParseRuleType == EInstanceDungeonExitConfirmBoxParseRule.ConfirmBox && ((int)val == 1 || (int)val == 2 || (int)val == 16))
		{
			if (InstanceDungeonEntranceModel.Instance.IsDungeonSupportArchive(id))
			{
				if (instanceDungeonExitConfirmBoxData.UnfinishedBoxId.GetValueOrDefault() == 0)
				{
					instanceDungeonExitConfirmBoxData.UnfinishedBoxId = 284;
				}
				if (instanceDungeonExitConfirmBoxData.UnfinishedTelBoxId.GetValueOrDefault() == 0)
				{
					instanceDungeonExitConfirmBoxData.UnfinishedTelBoxId = 284;
				}
			}
			else
			{
				if (instanceDungeonExitConfirmBoxData.UnfinishedBoxId.GetValueOrDefault() == 0)
				{
					instanceDungeonExitConfirmBoxData.UnfinishedBoxId = 285;
				}
				if (instanceDungeonExitConfirmBoxData.UnfinishedTelBoxId.GetValueOrDefault() == 0)
				{
					instanceDungeonExitConfirmBoxData.UnfinishedTelBoxId = 285;
				}
			}
			if (instanceDungeonExitConfirmBoxData.FinishBoxId.GetValueOrDefault() == 0)
			{
				instanceDungeonExitConfirmBoxData.FinishBoxId = 290;
			}
			if (instanceDungeonExitConfirmBoxData.FinishTelBoxId.GetValueOrDefault() == 0)
			{
				instanceDungeonExitConfirmBoxData.FinishTelBoxId = 290;
			}
		}
		return instanceDungeonExitConfirmBoxData;
	}

	public int? GetCurrentDungeonExitConfirmId()
	{
		IInstanceDungeonExitConfirmBoxData currentDungeonExitConfirmData = GetCurrentDungeonExitConfirmData();
		if (InstanceFinishSuccess != EInstanceFinishState.UnFinish)
		{
			return currentDungeonExitConfirmData.FinishBoxId;
		}
		return currentDungeonExitConfirmData.UnfinishedBoxId;
	}

	public int? GetCurrentDungeonTelExitConfirmId()
	{
		IInstanceDungeonExitConfirmBoxData currentDungeonExitConfirmData = GetCurrentDungeonExitConfirmData();
		if (Instance.InstanceFinishSuccess != EInstanceFinishState.UnFinish)
		{
			return currentDungeonExitConfirmData.FinishTelBoxId;
		}
		return currentDungeonExitConfirmData.UnfinishedTelBoxId;
	}

	public void ClearInstanceIdsWithSaveData()
	{
		InstanceIdsWithSaveData.Clear();
	}

	public void AddInstanceIdsWithSaveData(params int[] ids)
	{
		foreach (int item in ids)
		{
			InstanceIdsWithSaveData.Add(item);
		}
	}

	public bool GetIfInstanceHasSaveData(int instId)
	{
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			return RecallQuestModel.Instance.GetIfInstanceHasSaveData(instId);
		}
		return InstanceIdsWithSaveData.Contains(instId);
	}

	public static InstanceDungeonModel GetOrCreateInstance()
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
		_Instance = new InstanceDungeonModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InstanceDungeonModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public InstanceDungeonModel()
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected Obj, but got Unknown
	}
}
