using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Module.InstanceDungeon;
using Google.Protobuf.Collections;

[Model(0)]
public class DangoAbyssModel : ModelBase
{
	public bool LeaveFromAbyssWorld;

	private bool InAbyssFlowInternal;

	public int CurrentSelectEntranceId;

	public int CurrentSelectChallengeId;

	private int CurrentLayer;

	private int MaxLayer;

	private int GainBoxCount;

	private int MaxBoxCount;

	private int CurrentRoomId;

	private int CurrentChallengeId = 1;

	private int CurrentRouteId;

	private AbyssRankChallengeInfo? ChallengeRankInfo;

	private AbyssFormationInfo? CurrentFormationSelectInfo;

	private AbyssChallengeResultData? CurrentAbyssResultInfo;

	public Dictionary<int, Dictionary<int, int>> FormationIndex2DangoIdMapCache = new Dictionary<int, Dictionary<int, int>>();

	private Dictionary<int, int>? RoleSelectDangoMap;

	private int MaxScore;

	private int CurrentScore;

	private readonly Dictionary<int, Dictionary<int, AbyssDangoOwnerData>> DangoOwnerMap = new Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>();

	private bool ChallengeFinish;

	private DangoAbyssDefine.IAbyssLikeRecord[] AbyssLikedRecord = Array.Empty<DangoAbyssDefine.IAbyssLikeRecord>();

	private static DangoAbyssModel? _Instance;

	public static DangoAbyssModel Instance => _Instance;

	protected override bool OnLeaveLevel()
	{
		ChallengeFinish = false;
		CurrentRoomId = 0;
		return true;
	}

	public void OnAbyssChallengeResultNotify(AbyssChallengeResultNotify notify)
	{
		CurrentAbyssResultInfo = new AbyssChallengeResultData();
		CurrentAbyssResultInfo.Phrase(notify.Result);
		ChallengeFinish = true;
		SetLikeRecord((IEnumerable<AbyssLikeRecord>)notify.Result.LikeRecord);
	}

	public AbyssRankChallengeInfo GetChallengeRankInfo()
	{
		if (ChallengeRankInfo == null)
		{
			ChallengeRankInfo = new AbyssRankChallengeInfo();
		}
		return ChallengeRankInfo;
	}

	public void OnAnonymousNameStateChange(int challengeId, bool state)
	{
		GetChallengeRankInfo().SetIsOpenAnonymousName(challengeId, state);
	}

	public bool GetChallengeAnonymousNameState(int challengeId)
	{
		return GetChallengeRankInfo().GetAnonymousNameMode(challengeId);
	}

	public bool CheckPayShopRedDot()
	{
		foreach (PayShopGoods payShopGood in GetPayShopGoods())
		{
			if (payShopGood.GetIfNeedRemind())
			{
				return true;
			}
		}
		return false;
	}

	public List<PayShopGoods> GetPayShopGoods()
	{
		int openShopId = Instance.GetOpenShopId();
		return PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)openShopId, 1, isSort: false);
	}

	public void OnAbyssChallegenRankUpdate(AbyssRankListResponse notify)
	{
		GetChallengeRankInfo().OnChallengeRankInfoUpdate(notify);
	}

	public void OnAbyssChallengeSelfRankUpdate(AbyssSelfPassResponse notify)
	{
		GetChallengeRankInfo().OnSelfRankInfoUpdate(notify);
	}

	public void OnAbyssLikeNotify(AbyssLikeNotify notify)
	{
		if (CurrentAbyssResultInfo == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)28, "没有结算数据但是收到了喜欢通知", default(ReadOnlySpan<(string, object)>));
			return;
		}
		AbyssChallengeResultPlayerInfo playerInfoByPlayerId = CurrentAbyssResultInfo.GetPlayerInfoByPlayerId(notify.PlayerId);
		if (playerInfoByPlayerId == null)
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)28, "没有找到玩家数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		playerInfoByPlayerId.SetLikeCount(notify.LikeCount);
		SetLikeRecord((IEnumerable<AbyssLikeRecord>)notify.LikeRecord);
	}

	public int GetPlayerLikeCount(int playerId)
	{
		if (CurrentAbyssResultInfo == null)
		{
			return 0;
		}
		return CurrentAbyssResultInfo.GetPlayerInfoByPlayerId(playerId)?.GetLikeCount() ?? 0;
	}

	public void OnAbyssFormationRoleSelectUpdateNotify(AbyssRoleSelectUpdateNotify notify)
	{
		CurrentFormationSelectInfo = new AbyssFormationInfo();
		CurrentFormationSelectInfo.Phrase(notify);
	}

	public DangoAbyssActivityData? GetCurrentOpenAbyssActivityData()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, ActivityBaseData> item in ActivityModel.Instance.GetAllActivityMap())
		{
			if ((int)item.Value.Type == 44)
			{
				return item.Value as DangoAbyssActivityData;
			}
		}
		return null;
	}

	public AbyssDangoRoleData? GetDangoAbyssRoleData(int id)
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return currentOpenAbyssActivityData.GetRoleDataById(id);
	}

	public bool GetAbyssUnLockState(int id)
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return currentOpenAbyssActivityData.GetAbyssChallengeDataById(id).GetIfUnlock();
	}

	public int GetAbyssMaxProgress(int id)
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		return currentOpenAbyssActivityData.GetAbyssChallengeDataById(id).GetMaxProgress();
	}

	public bool GetAbyssTimeLimitState(int id)
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return currentOpenAbyssActivityData.GetAbyssChallengeDataById(id).GetOverUnlockTime();
	}

	public bool GetAbyssConditionFinishState(int id)
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return currentOpenAbyssActivityData.GetAbyssChallengeDataById(id).GetConditionFinishState();
	}

	public string GetAbyssUnlockTimeText(int id)
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return "";
		}
		return currentOpenAbyssActivityData.GetAbyssChallengeDataById(id).GetLeftTimeText();
	}

	public bool GetAbyssPreChallengeFinishState(int id)
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			Log.Instance.Info((ELogModule)202, (ELogAuthor)28, "当前深渊团子没有开启", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		return currentOpenAbyssActivityData.GetPreChallengeFinishState(id);
	}

	public bool CheckIsSelf(int playerId)
	{
		return PlayerInfoModel.Instance.GetId() == playerId;
	}

	public bool CheckInAbyss()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(CreatureModel.Instance.GetInstanceId());
		if (config.HasValue)
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 33)
			{
				return GameModeController.Instance.IsInInstance();
			}
		}
		return false;
	}

	public bool CheckInAbyssEditFormationState()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable dungeonConfig = BattleTeamModel.Instance.Context.GetDungeonConfig();
		if (!dungeonConfig.HasValue)
		{
			return false;
		}
		InstanceDungeon value = dungeonConfig.Value;
		if (value.InstSubType != 33)
		{
			return false;
		}
		return true;
	}

	public bool CheckAllDangoReady()
	{
		List<BattleRoleSlotData> allSlots = BattleTeamModel.Instance.GetAllSlots();
		int count = allSlots.Count;
		for (int i = 0; i < count; i++)
		{
			int? num = allSlots[i].RoleData?.PlayerId;
			if (num != 0 && num.HasValue && num == PlayerInfoModel.Instance.GetId())
			{
				int? roleConfigId = allSlots[i].RoleConfigId;
				AbyssDangoOwnerData roleOwnerData = GetRoleOwnerData(num.Value, roleConfigId.Value);
				if (roleOwnerData == null || roleOwnerData.DangoId <= 0)
				{
					return false;
				}
			}
		}
		return true;
	}

	public bool CheckIsInMatch()
	{
		return InstanceDungeonEntranceModel.Instance.GetMatchingState() != EInstanceMatchState.Default;
	}

	public void PhraseRoomInfo(AbyssChallengeRoomInfoNotify data)
	{
		CurrentLayer = data.CurFloor;
		MaxLayer = data.MaxFloor;
		MaxBoxCount = data.MaxBox;
		GainBoxCount = data.GainBox;
		CurrentRouteId = data.RouteId;
		CurrentChallengeId = data.ChallengeId;
		RoleSelectDangoMap = new Dictionary<int, int>((IDictionary<int, int>)data.RoleEquipMap);
		MaxScore = data.MaxScore;
		CurrentScore = data.CurScore;
		int currentRoomId = CurrentRoomId;
		CurrentRoomId = data.RoomId;
		if (currentRoomId == 0 && CurrentRoomId != 0)
		{
			EventSystem.Instance.Emit(EEventName.OnAbyssFirstRoomEnter);
		}
		SetLikeRecord((IEnumerable<AbyssLikeRecord>)data.LikeRecord);
	}

	public Dictionary<int, int> GetRoleSelectDangoMap()
	{
		return RoleSelectDangoMap ?? new Dictionary<int, int>();
	}

	public int GetAbyssLayer()
	{
		return CurrentLayer;
	}

	public int GetMaxLayer()
	{
		return MaxLayer;
	}

	public float GetCurrentAbyssCompletePercentage()
	{
		return (float)CurrentLayer / (float)MaxLayer;
	}

	public int GetCurrentRoomId()
	{
		return CurrentRoomId;
	}

	public int GetGainBoxCount()
	{
		return GainBoxCount;
	}

	public int GetMaxBoxCount()
	{
		return MaxBoxCount;
	}

	public bool GetInAbyssFlow()
	{
		return InAbyssFlowInternal;
	}

	public void SetInAbyssFlow(bool value)
	{
		InAbyssFlowInternal = value;
	}

	public AttrListScrollData[] GetPluginShowAttributeList(int id)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		Nullable dangoItemById = DangoAbyssConfig.Instance.GetDangoItemById(id);
		if (!dangoItemById.HasValue)
		{
			return Array.Empty<AttrListScrollData>();
		}
		AbyssItem value = dangoItemById.Value;
		ConfigPropValue[] array = value.Prop();
		for (int i = 0; i < array.Length; i++)
		{
			ConfigPropValue val = array[i];
			list.Add(new AttrListScrollData(val.Id, val.Value, 0.0, 0, val.IsRatio, CommonComponentDefine.EAttributeType.NormalType));
		}
		return list.ToArray();
	}

	public DangoAbyssDefine.DangoAbyssTagData[] GetPluginShowTagDataList(int itemId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		List<DangoAbyssDefine.DangoAbyssTagData> list = new List<DangoAbyssDefine.DangoAbyssTagData>();
		Nullable dangoItemById = DangoAbyssConfig.Instance.GetDangoItemById(itemId);
		if (!dangoItemById.HasValue)
		{
			return Array.Empty<DangoAbyssDefine.DangoAbyssTagData>();
		}
		AbyssItem value = dangoItemById.Value;
		foreach (KeyValuePair<int, int> item in value.AddTag())
		{
			DangoAbyssDefine.DangoAbyssTagData dangoAbyssTagData = new DangoAbyssDefine.DangoAbyssTagData();
			dangoAbyssTagData.TagId = item.Key;
			dangoAbyssTagData.Value = item.Value;
			list.Add(dangoAbyssTagData);
		}
		return list.ToArray();
	}

	public CSharpScript.Game.Module.Inventory.ItemConfig GetDangoItemConfig(int itemId)
	{
		return InventoryConfig.Instance.GetItemConfigData(itemId);
	}

	public int GetDangoItemBelongId(int incId)
	{
		return (GetCurrentOpenAbyssActivityData()?.GetPluginItemInfoById(incId)?.GetBelongRole()).GetValueOrDefault();
	}

	public int GetDangoBelongRoleId(int playerId, int id)
	{
		Dictionary<int, AbyssDangoOwnerData> playerOwnerDataMap = GetPlayerOwnerDataMap(playerId);
		int result = 0;
		foreach (KeyValuePair<int, AbyssDangoOwnerData> item in playerOwnerDataMap)
		{
			if (item.Value.DangoId == id)
			{
				result = item.Key;
				break;
			}
		}
		return result;
	}

	public bool GetDangoItemLockState(int incId)
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			return false;
		}
		return currentOpenAbyssActivityData.GetPluginItemInfoById(incId)?.GetIsLock() ?? false;
	}

	private Dictionary<int, AbyssDangoOwnerData> GetPlayerOwnerDataMap(int playerId)
	{
		if (!DangoOwnerMap.ContainsKey(playerId))
		{
			DangoOwnerMap[playerId] = new Dictionary<int, AbyssDangoOwnerData>();
		}
		return DangoOwnerMap[playerId];
	}

	public AbyssDangoOwnerData? GetPlayerRoleCfgOwnerData(int playerId, int roleCfgId)
	{
		if (roleCfgId == 0)
		{
			return null;
		}
		if (!DangoOwnerMap.ContainsKey(playerId))
		{
			DangoOwnerMap[playerId] = new Dictionary<int, AbyssDangoOwnerData>();
		}
		Dictionary<int, AbyssDangoOwnerData> dictionary = DangoOwnerMap[playerId];
		if (!dictionary.ContainsKey(roleCfgId))
		{
			dictionary[roleCfgId] = new AbyssDangoOwnerData();
		}
		return dictionary[roleCfgId];
	}

	private void ResetDangoOwnerDataByRoleId(int playerId, int roleConfigId)
	{
		AbyssDangoOwnerData roleOwnerData = GetRoleOwnerData(playerId, roleConfigId);
		if (roleOwnerData != null)
		{
			roleOwnerData.PlayerId = playerId;
			roleOwnerData.RoleCfgId = roleConfigId;
			roleOwnerData.DangoId = 0;
		}
	}

	public AbyssDangoOwnerData? GetRoleOwnerData(int playerId, int roleConfigId)
	{
		return GetPlayerRoleCfgOwnerData(playerId, roleConfigId);
	}

	public void RefreshOwnerListByMatchTeamInfo(MatchTeamInfo? matchTeamInfo)
	{
		if (matchTeamInfo == null)
		{
			return;
		}
		foreach (MatchPlayerInfo playerInfo in matchTeamInfo.PlayerInfos)
		{
			int playerId = playerInfo.PlayerId;
			foreach (MatchRoleInfo item in playerInfo.RoleInfo)
			{
				ResetDangoOwnerDataByRoleId(playerId, item.RoleId);
				AbyssDangoOwnerData roleOwnerData = GetRoleOwnerData(playerId, item.RoleId);
				int roleId = item.RoleId;
				if (roleOwnerData == null)
				{
					continue;
				}
				roleOwnerData.PlayerId = playerId;
				roleOwnerData.RoleCfgId = roleId;
				MatchRoleContext roleContext = item.RoleContext;
				int? num;
				if (roleContext == null)
				{
					num = null;
				}
				else
				{
					AbyssMatchRoleContext abyssCtx = roleContext.AbyssCtx;
					if (abyssCtx == null)
					{
						num = null;
					}
					else
					{
						AbyssRoleInfo roleInfo = abyssCtx.RoleInfo;
						num = ((roleInfo != null) ? new int?(roleInfo.Id) : ((int?)null));
					}
				}
				int? num2 = num;
				roleOwnerData.DangoId = num2.GetValueOrDefault();
				MatchRoleContext roleContext2 = item.RoleContext;
				int? num3;
				if (roleContext2 == null)
				{
					num3 = null;
				}
				else
				{
					AbyssMatchRoleContext abyssCtx2 = roleContext2.AbyssCtx;
					if (abyssCtx2 == null)
					{
						num3 = null;
					}
					else
					{
						AbyssRoleInfo roleInfo2 = abyssCtx2.RoleInfo;
						num3 = ((roleInfo2 != null) ? new int?(roleInfo2.Level) : ((int?)null));
					}
				}
				num2 = num3;
				roleOwnerData.DangoLevel = num2.GetValueOrDefault();
				MatchRoleContext roleContext3 = item.RoleContext;
				object obj;
				if (roleContext3 == null)
				{
					obj = null;
				}
				else
				{
					AbyssMatchRoleContext abyssCtx3 = roleContext3.AbyssCtx;
					if (abyssCtx3 == null)
					{
						obj = null;
					}
					else
					{
						AbyssRoleInfo roleInfo3 = abyssCtx3.RoleInfo;
						obj = ((roleInfo3 != null) ? roleInfo3.EquipItems : null);
					}
				}
				RepeatedField<int> val = (RepeatedField<int>)obj;
				if (val != null)
				{
					int[] array = new int[val.Count];
					val.CopyTo(array, 0);
					roleOwnerData.DangoEquipIds = array;
				}
				else
				{
					roleOwnerData.DangoEquipIds = Array.Empty<int>();
				}
			}
		}
	}

	public Dictionary<int, int[]> CacheDangoSelect(int playerId, int roleConfigId, int dangoId)
	{
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
		Dictionary<int, AbyssDangoOwnerData> playerOwnerDataMap = GetPlayerOwnerDataMap(playerId);
		int num = 0;
		if (dangoId != 0)
		{
			int? num2 = GetRoleOwnerData(playerId, roleConfigId)?.DangoId;
			foreach (KeyValuePair<int, AbyssDangoOwnerData> item in playerOwnerDataMap)
			{
				if (item.Value.DangoId == dangoId && item.Value.RoleCfgId != roleConfigId)
				{
					item.Value.DangoId = 0;
					item.Value.PlayerId = playerId;
					num = item.Key;
					break;
				}
			}
			AbyssDangoOwnerData playerRoleCfgOwnerData = GetPlayerRoleCfgOwnerData(playerId, num);
			if (playerRoleCfgOwnerData != null)
			{
				playerRoleCfgOwnerData.DangoId = num2.GetValueOrDefault();
			}
		}
		AbyssDangoOwnerData playerRoleCfgOwnerData2 = GetPlayerRoleCfgOwnerData(playerId, roleConfigId);
		if (playerRoleCfgOwnerData2 != null)
		{
			playerRoleCfgOwnerData2.DangoId = dangoId;
			playerRoleCfgOwnerData2.PlayerId = playerId;
		}
		List<int> list = new List<int>();
		list.Add(roleConfigId);
		if (num != 0)
		{
			list.Add(num);
		}
		dictionary[playerId] = new int[2] { roleConfigId, num };
		RefreshOwnDataAfterChange(playerId);
		return dictionary;
	}

	public float GetInstanceProgress()
	{
		return Math.Min((float)CurrentScore / (float)MaxScore, 1f);
	}

	public string GetInstanceReviveTipTips()
	{
		int currentShareReviveTimes = DeadReviveModel.Instance.CurrentShareReviveTimes;
		return $"{currentShareReviveTimes}";
	}

	public string GetInstanceFloorProgressText()
	{
		float value = Instance.GetCurrentAbyssCompletePercentage() * 100f;
		return $"{value:F2}%";
	}

	public string GetInstanceFloorText()
	{
		int abyssLayer = GetAbyssLayer();
		int maxLayer = GetMaxLayer();
		return $"{abyssLayer}/{maxLayer}";
	}

	public string GetInstanceFloorDetailProgressText()
	{
		return GetInstanceFloorText();
	}

	public int GetCurrentChallengeId()
	{
		return CurrentChallengeId;
	}

	public int GetCurrentAbyssFullTime()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AbyssInst value = DangoAbyssConfig.Instance.GetDangoAbyssInstById(CurrentChallengeId).Value;
		return value.TotalTime;
	}

	public int GetCurrentAbyssTotalScore()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AbyssInst value = DangoAbyssConfig.Instance.GetDangoAbyssInstById(CurrentChallengeId).Value;
		return value.TotalScore;
	}

	public Dictionary<int, int> GetCurrentAbyssTreasureMap()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AbyssInst value = DangoAbyssConfig.Instance.GetDangoAbyssInstById(CurrentChallengeId).Value;
		return value.RewardTime();
	}

	public bool IsPlanarDungeon()
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		AbyssInst value = DangoAbyssConfig.Instance.GetDangoAbyssInstByInstId(CreatureModel.Instance.GetInstanceId()).Value;
		return value.PlanarDungeon;
	}

	public string GetCurrentAbyssName()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentChallengeId == 0)
		{
			return "";
		}
		AbyssInst value = DangoAbyssConfig.Instance.GetDangoAbyssInstById(CurrentChallengeId).Value;
		string title = value.Title;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("DangoInfoName", (string)null);
		if (string.IsNullOrEmpty(localTextNew))
		{
			return "";
		}
		return StringUtils.Format(localTextNew, new string[1] { ConfigMultiTextLang.GetLocalTextNew(title, (string)null) });
	}

	public string GetCurrentRouteDesc()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentRouteId == 0)
		{
			return "";
		}
		AbyssRoute value = DangoAbyssConfig.Instance.GetAbyssRouteByRouteIdAndFloorId(CurrentRouteId, CurrentLayer).Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Desc, (string)null);
	}

	public string GetInstanceRemainTimeText()
	{
		double challengeRemainTime = InstanceDungeonModel.Instance.GetInstanceDungeonInfo().Tree.GetChallengeRemainTime();
		return TimeUtil.Instance.GetTimeDataFormat(Math.Ceiling(challengeRemainTime));
	}

	public int GetOpenShopId()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int num = GetCurrentOpenAbyssActivityData()?.Id ?? 0;
		if (num > 0)
		{
			AbyssActivity value = DangoAbyssConfig.Instance.GetAbyssActivityData(num).Value;
			return value.ShopId;
		}
		return 0;
	}

	public void RefreshOwnDataAfterChange(int playerId)
	{
		foreach (KeyValuePair<int, AbyssDangoOwnerData> item in GetPlayerOwnerDataMap(playerId))
		{
			RefreshOwnData(item.Key, item.Value);
		}
	}

	private void RefreshOwnData(int roleId, AbyssDangoOwnerData data)
	{
		List<BattleRoleSlotData> allSlots = BattleTeamModel.Instance.GetAllSlots();
		if (data.PlayerId != PlayerInfoModel.Instance.GetId())
		{
			return;
		}
		AbyssDangoRoleData dangoAbyssRoleData = Instance.GetDangoAbyssRoleData(data.DangoId);
		if (dangoAbyssRoleData == null)
		{
			return;
		}
		bool flag = false;
		foreach (BattleRoleSlotData item in allSlots)
		{
			if (item.RoleConfigId == roleId)
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			GetPlayerOwnerDataMap(data.PlayerId).Remove(roleId);
			return;
		}
		data.DangoLevel = dangoAbyssRoleData.GetLevel();
		data.DangoEquipIds = dangoAbyssRoleData.GetEquipItemConfigIdList();
	}

	public AbyssMatchChangeRoleContext? GetMatchDangoRoleOwnData(int playerId, List<int> roleIdList)
	{
		AbyssMatchChangeRoleContext val = AbyssMatchChangeRoleContext.Create();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (int roleId in roleIdList)
		{
			dictionary[roleId] = GetRoleOwnerData(playerId, roleId)?.DangoId ?? 0;
		}
		val.RoleEquipMap.Add((IDictionary<int, int>)dictionary);
		return val;
	}

	public AbyssDangoRoleData[] GetAllDangoList()
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			return Array.Empty<AbyssDangoRoleData>();
		}
		return currentOpenAbyssActivityData.GetAllDangoList();
	}

	public AbyssPluginItemInfo? GetPluginItemInfoById(int incId)
	{
		return GetCurrentOpenAbyssActivityData()?.GetPluginItemInfoById(incId);
	}

	public Nullable GetPluginItemConfigByIncId(int incId)
	{
		return GetPluginItemInfoById(incId)?.GetConfig().As<AbyssItem>();
	}

	public AbyssPluginItemInfo[] GetPluginItemListByType(DangoAbyssDefine.ESlotType slotType)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		AbyssPluginItemInfo[] allPluginItemList = GetAllPluginItemList();
		List<AbyssPluginItemInfo> list = new List<AbyssPluginItemInfo>();
		AbyssPluginItemInfo[] array = allPluginItemList;
		foreach (AbyssPluginItemInfo abyssPluginItemInfo in array)
		{
			AbyssItem value = abyssPluginItemInfo.GetConfig().As<AbyssItem>().Value;
			if (value.SlotType == (int)slotType)
			{
				list.Add(abyssPluginItemInfo);
			}
		}
		return list.ToArray();
	}

	public AbyssPluginItemInfo[] GetAllPluginItemList()
	{
		DangoAbyssActivityData currentOpenAbyssActivityData = GetCurrentOpenAbyssActivityData();
		if (currentOpenAbyssActivityData == null)
		{
			return Array.Empty<AbyssPluginItemInfo>();
		}
		return currentOpenAbyssActivityData.GetPluginItemInfoAll();
	}

	public void InitCacheDangoOwnerMap()
	{
		DangoOwnerMap.Clear();
		foreach (KeyValuePair<int, Dictionary<int, AbyssDangoOwnerData>> item in GetCacheDangoOwnerMap())
		{
			foreach (KeyValuePair<int, AbyssDangoOwnerData> item2 in item.Value)
			{
				if (item2.Value.DangoId != 0 && !GetDangoAbyssRoleData(item2.Value.DangoId).GetIfLock())
				{
					DangoOwnerMap[item.Key] = item.Value;
				}
			}
		}
	}

	public Dictionary<int, Dictionary<int, AbyssDangoOwnerData>> GetCacheDangoOwnerMap()
	{
		return LocalStorage.GetPlayer<Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>>(ELocalStoragePlayerKey.AbyssDangoFormationSelect) ?? new Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>();
	}

	public void SaveCacheDangoOwnerMap()
	{
		Dictionary<int, Dictionary<int, AbyssDangoOwnerData>> dictionary = new Dictionary<int, Dictionary<int, AbyssDangoOwnerData>>();
		foreach (KeyValuePair<int, Dictionary<int, AbyssDangoOwnerData>> item in DangoOwnerMap)
		{
			if (item.Key != PlayerInfoModel.Instance.GetId().Value)
			{
				continue;
			}
			Dictionary<int, AbyssDangoOwnerData> dictionary2 = new Dictionary<int, AbyssDangoOwnerData>();
			foreach (KeyValuePair<int, AbyssDangoOwnerData> item2 in item.Value)
			{
				dictionary2[item2.Key] = item2.Value;
			}
			dictionary[item.Key] = dictionary2;
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.AbyssDangoFormationSelect, dictionary);
	}

	public bool CheckInDangoAbyssInstance()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (instanceId == 0)
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 33)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIfInSmallWorldInstance()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		if (instanceId == 0)
		{
			return false;
		}
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			if (valueOrDefault.InstSubType == 12 && config.HasValue)
			{
				valueOrDefault = config.GetValueOrDefault();
				if (valueOrDefault.WorldDungeonSubType == 1)
				{
					return true;
				}
			}
		}
		return false;
	}

	public DangoAbyssDefine.EAbyssItemTipsState GetDangoAbyssItemTipsConfirmState(DangoAbyssDefine.IAbyssItemTipsData data)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		if (data.IncId == 0 || data.DangoId < 0 || data.SlotIndex < 0)
		{
			return DangoAbyssDefine.EAbyssItemTipsState.None;
		}
		AbyssItem value = Instance.GetPluginItemInfoById(data.IncId).GetConfig().As<AbyssItem>()
			.Value;
		DangoAbyssDefine.ESlotType slotTypeByIndex = DangoAbyssConfig.Instance.GetSlotTypeByIndex(data.SlotIndex);
		if (value.SlotType != (int)slotTypeByIndex)
		{
			return DangoAbyssDefine.EAbyssItemTipsState.None;
		}
		int dangoItemBelongId = Instance.GetDangoItemBelongId(data.IncId);
		if (dangoItemBelongId != 0 && data.DangoId != dangoItemBelongId && value.SlotType == 1)
		{
			return DangoAbyssDefine.EAbyssItemTipsState.ErrorDango;
		}
		if (CheckLimitPassiveSame(data))
		{
			return DangoAbyssDefine.EAbyssItemTipsState.Same;
		}
		if (CheckLimitPassiveRepeat(data))
		{
			return DangoAbyssDefine.EAbyssItemTipsState.Repeat;
		}
		return GetItemTipsAvailableConfirmState(data);
	}

	private bool CheckLimitPassiveSame(DangoAbyssDefine.IAbyssItemTipsData data)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		AbyssPluginItemInfo? pluginItemInfoById = Instance.GetPluginItemInfoById(data.IncId);
		AbyssItem value = pluginItemInfoById.GetConfig().As<AbyssItem>().Value;
		int belongRole = pluginItemInfoById.GetBelongRole();
		bool flag = value.SlotType == 2 && belongRole > 0;
		if ((belongRole == data.DangoId) & flag)
		{
			return true;
		}
		return false;
	}

	private bool CheckLimitPassiveRepeat(DangoAbyssDefine.IAbyssItemTipsData data)
	{
		int roleId = Instance.GetPluginItemInfoById(data.IncId).GetRoleId();
		bool flag = roleId > 0 && roleId == data.DangoId;
		int[] equipItems = Instance.GetDangoAbyssRoleData(data.DangoId).GetEquipItems();
		(bool, int) tuple = CheckRepeatPassivePlugin(equipItems, data.IncId);
		if (tuple.Item1 && tuple.Item2 != data.SlotIndex && !flag)
		{
			return true;
		}
		return false;
	}

	private DangoAbyssDefine.EAbyssItemTipsState GetItemTipsAvailableConfirmState(DangoAbyssDefine.IAbyssItemTipsData data)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		AbyssPluginItemInfo pluginItemInfoById = Instance.GetPluginItemInfoById(data.IncId);
		AbyssItem value = pluginItemInfoById.GetConfig().As<AbyssItem>().Value;
		int roleId = pluginItemInfoById.GetRoleId();
		int pluginItemIncIdBySlotIndex = GetPluginItemIncIdBySlotIndex(data.DangoId, data.SlotIndex);
		if (roleId > 0 && roleId != data.DangoId)
		{
			return DangoAbyssDefine.EAbyssItemTipsState.DiffDango;
		}
		if (roleId > 0 && roleId == data.DangoId)
		{
			if (pluginItemIncIdBySlotIndex > 0 && pluginItemIncIdBySlotIndex == data.IncId)
			{
				return DangoAbyssDefine.EAbyssItemTipsState.TakeOff;
			}
			if (pluginItemIncIdBySlotIndex > 0 && pluginItemIncIdBySlotIndex != data.IncId)
			{
				return DangoAbyssDefine.EAbyssItemTipsState.Switch;
			}
			return DangoAbyssDefine.EAbyssItemTipsState.Move;
		}
		int belongRole = pluginItemInfoById.GetBelongRole();
		if (value.SlotType == 2 && belongRole > 0)
		{
			return GetLimitPassiveItemTipsConfirmState(data);
		}
		if (roleId == 0)
		{
			if (pluginItemIncIdBySlotIndex > 0)
			{
				return DangoAbyssDefine.EAbyssItemTipsState.Replace;
			}
			return DangoAbyssDefine.EAbyssItemTipsState.PutOn;
		}
		return DangoAbyssDefine.EAbyssItemTipsState.None;
	}

	private DangoAbyssDefine.EAbyssItemTipsState GetLimitPassiveItemTipsConfirmState(DangoAbyssDefine.IAbyssItemTipsData data)
	{
		int pluginItemIncIdBySlotIndex = GetPluginItemIncIdBySlotIndex(data.DangoId, data.SlotIndex);
		if (Instance.GetPluginItemInfoById(data.IncId).GetBelongRole() == data.DangoId)
		{
			return DangoAbyssDefine.EAbyssItemTipsState.Same;
		}
		int[] equipItems = Instance.GetDangoAbyssRoleData(data.DangoId).GetEquipItems();
		(bool, int) tuple = CheckRepeatPassivePlugin(equipItems, data.IncId);
		if (!tuple.Item1)
		{
			if (pluginItemIncIdBySlotIndex > 0)
			{
				return DangoAbyssDefine.EAbyssItemTipsState.Replace;
			}
			return DangoAbyssDefine.EAbyssItemTipsState.PutOn;
		}
		if (tuple.Item2 == data.SlotIndex)
		{
			return DangoAbyssDefine.EAbyssItemTipsState.Replace;
		}
		return DangoAbyssDefine.EAbyssItemTipsState.Repeat;
	}

	private (bool, int) CheckRepeatPassivePlugin(int[] incIdList, int newIncId)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		int belongRole = Instance.GetPluginItemInfoById(newIncId).GetBelongRole();
		for (int i = 0; i < incIdList.Length; i++)
		{
			int num = incIdList[i];
			if (num > 0)
			{
				AbyssPluginItemInfo? pluginItemInfoById = Instance.GetPluginItemInfoById(num);
				int belongRole2 = pluginItemInfoById.GetBelongRole();
				AbyssItem value = pluginItemInfoById.GetConfig().As<AbyssItem>().Value;
				if (value.SlotType == 2 && belongRole2 > 0 && belongRole2 == belongRole)
				{
					return (true, i);
				}
			}
		}
		return (false, -1);
	}

	private int[] SwitchIndexWithValue(int[] list, int value, int newIndex)
	{
		int num = -1;
		int num2 = list[newIndex];
		for (int i = 0; i < list.Length; i++)
		{
			if (list[i] == value)
			{
				num = i;
			}
		}
		list[newIndex] = value;
		list[num] = num2;
		return list;
	}

	public int[] GetDangoAbyssItemNewEquip(DangoAbyssDefine.IAbyssItemTipsData data, DangoAbyssDefine.EAbyssItemTipsState state)
	{
		List<int> list = new List<int>(Instance.GetDangoAbyssRoleData(data.DangoId).GetEquipItems());
		int slotIndex = data.SlotIndex;
		switch (state)
		{
		case DangoAbyssDefine.EAbyssItemTipsState.DiffDango:
		case DangoAbyssDefine.EAbyssItemTipsState.Replace:
		case DangoAbyssDefine.EAbyssItemTipsState.PutOn:
			list[slotIndex] = data.IncId;
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.Switch:
		case DangoAbyssDefine.EAbyssItemTipsState.Move:
			list = new List<int>(SwitchIndexWithValue(list.ToArray(), data.IncId, slotIndex));
			break;
		case DangoAbyssDefine.EAbyssItemTipsState.TakeOff:
			list[slotIndex] = 0;
			break;
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("dangoId", data.DangoId);
			buffer[1] = ("state", (int)state);
			instance.Error((ELogModule)202, (ELogAuthor)76, "非法的插件装备状态", (ReadOnlySpan<(string, object)>)buffer);
			break;
		}
		}
		return list.ToArray();
	}

	public int GetPluginItemIncIdBySlotIndex(int roleId, int slotIndex)
	{
		return Instance.GetDangoAbyssRoleData(roleId).GetPluginSlotData(slotIndex)?.GetIncId() ?? 0;
	}

	public int GetSlotUnlockLevel(int dangoId, int slotIndex)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		AbyssDangoRoleData? dangoAbyssRoleData = GetDangoAbyssRoleData(dangoId);
		int slotUnlockCount = GetSlotUnlockCount(slotIndex);
		foreach (AbyssRoleLevel levelGroupConfig in dangoAbyssRoleData.GetLevelGroupConfigs())
		{
			AbyssRoleLevel current = levelGroupConfig;
			if (current.PluginNum == slotUnlockCount)
			{
				return current.Level;
			}
		}
		return -1;
	}

	private int GetSlotUnlockCount(int slotIndex)
	{
		if (slotIndex == 0)
		{
			return 9;
		}
		return slotIndex;
	}

	public bool GetSlotLockState(int dangoId, int slotIndex)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		AbyssDangoRoleData dangoAbyssRoleData = GetDangoAbyssRoleData(dangoId);
		if (dangoAbyssRoleData == null || dangoAbyssRoleData.GetIfLock())
		{
			return true;
		}
		Nullable levelConfig = dangoAbyssRoleData.GetLevelConfig();
		int slotUnlockCount = GetSlotUnlockCount(slotIndex);
		AbyssRoleLevel value = levelConfig.Value;
		return value.PluginNum < slotUnlockCount;
	}

	public string GetPluginItemQualityIcon(int itemId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoItemById = DangoAbyssConfig.Instance.GetDangoItemById(itemId);
		if (!dangoItemById.HasValue)
		{
			return "";
		}
		DangoAbyssConfig instance = DangoAbyssConfig.Instance;
		AbyssItem value = dangoItemById.Value;
		Nullable abyssQualityById = instance.GetAbyssQualityById(value.QualityId);
		if (!abyssQualityById.HasValue)
		{
			return "";
		}
		AbyssQuality value2 = abyssQualityById.Value;
		string result = value2.AbyssItemBg;
		value = dangoItemById.Value;
		switch (value.SlotType)
		{
		case 1:
			value2 = abyssQualityById.Value;
			result = value2.AbyssCoreItemBg;
			break;
		case 2:
			value2 = abyssQualityById.Value;
			result = value2.AbyssPassiveItemBg;
			break;
		}
		return result;
	}

	public bool IsPluginHasValidTag(int roleId, AbyssPluginItemInfo item)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		AbyssItem value = GetPluginItemConfigByIncId(item.GetUniqueId()).Value;
		Dictionary<int, int> dictionary = value.AddTag();
		if (dictionary.Count > 0)
		{
			foreach (int key in dictionary.Keys)
			{
				if (IsTagTypeCorrect(roleId, key, DangoAbyssDefine.ETagDataGetType.Valid))
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool IsTagTypeCorrect(int roleId, int tagId, DangoAbyssDefine.ETagDataGetType getType)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoPluginPropDescById = DangoAbyssConfig.Instance.GetDangoPluginPropDescById(tagId);
		AbyssDangoRoleData dangoAbyssRoleData = GetDangoAbyssRoleData(roleId);
		if (!dangoPluginPropDescById.HasValue || dangoAbyssRoleData == null)
		{
			return false;
		}
		AbyssPluginPropDesc value = dangoPluginPropDescById.Value;
		int addType = value.AddType;
		AbyssLittleRole value2 = dangoAbyssRoleData.GetConfig().Value;
		int[] array = value2.TagList();
		if (addType == 5 || addType == 4)
		{
			return getType != DangoAbyssDefine.ETagDataGetType.InValid;
		}
		bool flag = false;
		int[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i] == tagId)
			{
				flag = true;
				break;
			}
		}
		if (flag && getType != DangoAbyssDefine.ETagDataGetType.InValid)
		{
			return true;
		}
		if (!flag && getType == DangoAbyssDefine.ETagDataGetType.InValid)
		{
			return true;
		}
		return false;
	}

	private Dictionary<int, int> AddTagsToMap(Dictionary<int, int> map, Dictionary<int, int> tags)
	{
		foreach (KeyValuePair<int, int> tag in tags)
		{
			if (map.ContainsKey(tag.Key))
			{
				map[tag.Key] = map[tag.Key] + tag.Value;
			}
			else
			{
				map[tag.Key] = tag.Value;
			}
		}
		return map;
	}

	public DangoAbyssDefine.DangoAbyssTagData[] GetDangoTagData(int roleId, DangoAbyssDefine.ETagDataGetType getType)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		AbyssDangoRoleData? dangoAbyssRoleData = GetDangoAbyssRoleData(roleId);
		Nullable config = dangoAbyssRoleData.GetConfig();
		int[] equipItems = dangoAbyssRoleData.GetEquipItems();
		AbyssLittleRole value = config.Value;
		int[] array = value.TagList();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int[] array2;
		if (array.Length != 0 && getType != DangoAbyssDefine.ETagDataGetType.InValid)
		{
			array2 = array;
			foreach (int key in array2)
			{
				dictionary[key] = 0;
			}
		}
		array2 = equipItems;
		foreach (int num in array2)
		{
			if (num > 0)
			{
				AbyssItem value2 = GetPluginItemConfigByIncId(num).Value;
				Dictionary<int, int> dictionary2 = value2.AddTag();
				if (dictionary2.Count > 0)
				{
					dictionary = AddTagsToMap(dictionary, dictionary2);
				}
			}
		}
		List<DangoAbyssDefine.DangoAbyssTagData> list = new List<DangoAbyssDefine.DangoAbyssTagData>();
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			if (IsTagTypeCorrect(roleId, item.Key, getType))
			{
				DangoAbyssDefine.DangoAbyssTagData dangoAbyssTagData = new DangoAbyssDefine.DangoAbyssTagData();
				dangoAbyssTagData.TagId = item.Key;
				dangoAbyssTagData.Value = item.Value;
				list.Add(dangoAbyssTagData);
			}
		}
		list.Sort((DangoAbyssDefine.DangoAbyssTagData dataA, DangoAbyssDefine.DangoAbyssTagData dataB) =>
		{
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			Nullable dangoPluginPropDescById = DangoAbyssConfig.Instance.GetDangoPluginPropDescById(dataA.TagId);
			AbyssPluginPropDesc value3 = DangoAbyssConfig.Instance.GetDangoPluginPropDescById(dataB.TagId).Value;
			int addType = value3.AddType;
			value3 = dangoPluginPropDescById.Value;
			return addType - value3.AddType;
		});
		return list.ToArray();
	}

	private bool CheckOverMaxValue(int value, int maxValue)
	{
		if (maxValue < 0)
		{
			return value < maxValue;
		}
		return value > maxValue;
	}

	public string GetFormatAttributeValueByTagId(int value, int tagId, bool? hideMax = null)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0193: Unknown result type (might be due to invalid IL or missing references)
		//IL_0198: Unknown result type (might be due to invalid IL or missing references)
		//IL_0170: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bd: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoPluginPropDescById = DangoAbyssConfig.Instance.GetDangoPluginPropDescById(tagId);
		if (!dangoPluginPropDescById.HasValue)
		{
			return "";
		}
		AbyssPluginPropDesc value2 = dangoPluginPropDescById.Value;
		if (value2.AddType == 5)
		{
			AbyssDangoRoleData dangoAbyssRoleData = GetDangoAbyssRoleData(value);
			if (dangoAbyssRoleData == null || !dangoAbyssRoleData.GetConfig().HasValue)
			{
				return $"id{value}";
			}
			AbyssLittleRole value3 = dangoAbyssRoleData.GetConfig().Value;
			return ConfigMultiTextLang.GetLocalTextNew(value3.Name, (string)null) ?? $"id{value}";
		}
		value2 = dangoPluginPropDescById.Value;
		string text = value2.TextFormat;
		if (hideMax != true)
		{
			value2 = dangoPluginPropDescById.Value;
			if (value2.AddType != 4)
			{
				int value4 = value;
				value2 = dangoPluginPropDescById.Value;
				if (CheckOverMaxValue(value4, value2.MaxValue))
				{
					value2 = dangoPluginPropDescById.Value;
					text = value2.MaxTextFormat;
				}
				goto IL_0127;
			}
		}
		value2 = dangoPluginPropDescById.Value;
		text = value2.NoMaxTextFormat;
		goto IL_0127;
		IL_0127:
		string text2 = value.ToString();
		value2 = dangoPluginPropDescById.Value;
		string text3 = value2.MaxValue.ToString();
		value2 = dangoPluginPropDescById.Value;
		if (value2.AddType == 1)
		{
			text2 = TipsDataTool.GetPropRatioValue(value, isRatio: false).ToString();
			value2 = dangoPluginPropDescById.Value;
			text3 = TipsDataTool.GetPropRatioValue(value2.MaxValue, isRatio: false).ToString();
		}
		else
		{
			value2 = dangoPluginPropDescById.Value;
			if (value2.AddType == 2)
			{
				text2 = TipsDataTool.GetPropRatioValue(value, isRatio: true).ToString();
				value2 = dangoPluginPropDescById.Value;
				text3 = TipsDataTool.GetPropRatioValue(value2.MaxValue, isRatio: true).ToString();
			}
		}
		string result = "";
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(text, (string)null);
		if (string.IsNullOrEmpty(localTextNew))
		{
			return result;
		}
		if (hideMax == true)
		{
			return StringUtils.Format(localTextNew, new string[1] { text2 });
		}
		return StringUtils.Format(localTextNew, new string[2] { text2, text3 });
	}

	public DangoAbyssDefine.ESlotSwitchType GetSlotSwitchTypeByData(AbyssDangoRoleSlotData? oldData, AbyssDangoRoleSlotData? newData)
	{
		if (newData == null || oldData == newData)
		{
			return DangoAbyssDefine.ESlotSwitchType.None;
		}
		int num = oldData?.GetIncId() ?? 0;
		int num2 = newData?.GetIncId() ?? 0;
		if (num <= 0 && num2 > 0)
		{
			return DangoAbyssDefine.ESlotSwitchType.PutOn;
		}
		if (num > 0 && num2 <= 0)
		{
			return DangoAbyssDefine.ESlotSwitchType.TakeOff;
		}
		if (num > 0 && num2 > 0 && num != num2)
		{
			return DangoAbyssDefine.ESlotSwitchType.Replace;
		}
		return DangoAbyssDefine.ESlotSwitchType.None;
	}

	public ConfigPropValue[] GetDangoAddPropData(int roleId)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		int[] equipItems = GetDangoAbyssRoleData(roleId).GetEquipItems();
		List<ConfigPropValue> list = new List<ConfigPropValue>();
		int[] array = equipItems;
		foreach (int num in array)
		{
			if (num > 0)
			{
				AbyssItem value = GetPluginItemConfigByIncId(num).Value;
				ConfigPropValue[] array2 = value.Prop();
				foreach (ConfigPropValue item in array2)
				{
					list.Add(item);
				}
			}
		}
		return list.ToArray();
	}

	public ConfigPropValue[] GetDangoBaseProp(int roleId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		AbyssRoleLevel value = GetDangoAbyssRoleData(roleId).GetLevelConfig().Value;
		return value.Prop();
	}

	public AttrListScrollData[] GetDangoShowAttributeList(int roleId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		ConfigPropValue[] dangoBaseProp = GetDangoBaseProp(roleId);
		ConfigPropValue[] dangoAddPropData = GetDangoAddPropData(roleId);
		ConfigPropValue[] array = dangoBaseProp;
		for (int i = 0; i < array.Length; i++)
		{
			ConfigPropValue val = array[i];
			double propRatioValue = TipsDataTool.GetPropRatioValue(val.Value, val.IsRatio);
			list.Add(new RoleAttrListScrollData(val.Id, propRatioValue, 0.0, 0, val.IsRatio, CommonComponentDefine.EAttributeType.NormalType));
		}
		array = dangoAddPropData;
		for (int i = 0; i < array.Length; i++)
		{
			ConfigPropValue val2 = array[i];
			bool flag = false;
			double propRatioValue2 = TipsDataTool.GetPropRatioValue(val2.Value, val2.IsRatio);
			foreach (AttrListScrollData item in list)
			{
				if (item.Id == val2.Id && item.IsRatio == val2.IsRatio)
				{
					item.AddValue += propRatioValue2;
					flag = true;
				}
			}
			if (!flag)
			{
				list.Add(new RoleAttrListScrollData(val2.Id, 0.0, propRatioValue2, 0, val2.IsRatio, CommonComponentDefine.EAttributeType.NormalType));
			}
		}
		return list.ToArray();
	}

	private AttrListScrollData[] GetEquipViewAttributeScrollData(int roleId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		ConfigPropValue[] dangoAddPropData = GetDangoAddPropData(roleId);
		List<AttrListScrollData> list = new List<AttrListScrollData>();
		ConfigPropValue[] array = dangoAddPropData;
		for (int i = 0; i < array.Length; i++)
		{
			ConfigPropValue val = array[i];
			bool flag = false;
			foreach (AttrListScrollData item in list)
			{
				if (item.Id == val.Id && item.IsRatio == val.IsRatio)
				{
					item.AddValue += val.Value;
					flag = true;
				}
			}
			if (!flag)
			{
				list.Add(new AttrListScrollData(val.Id, 0.0, val.Value, 0, val.IsRatio, CommonComponentDefine.EAttributeType.NormalType));
			}
		}
		return list.ToArray();
	}

	public List<DangoAbyssDefine.EquipViewAttributeData> GetEquipViewAttributeDataById(int roleId)
	{
		DangoAbyssDefine.EquipViewAttributeData equipViewAttributeData = new DangoAbyssDefine.EquipViewAttributeData();
		equipViewAttributeData.IsValid = true;
		AttrListScrollData[] equipViewAttributeScrollData = GetEquipViewAttributeScrollData(roleId);
		DangoAbyssDefine.DangoAbyssTagData[] dangoTagData = GetDangoTagData(roleId, DangoAbyssDefine.ETagDataGetType.Valid);
		List<DangoAbyssDefine.EquipViewAttributeData> list = new List<DangoAbyssDefine.EquipViewAttributeData>();
		if (equipViewAttributeScrollData.Length + dangoTagData.Length > 0)
		{
			list = new List<DangoAbyssDefine.EquipViewAttributeData> { equipViewAttributeData };
			DangoAbyssDefine.DangoAbyssTagData[] array = dangoTagData;
			foreach (DangoAbyssDefine.DangoAbyssTagData tag in array)
			{
				DangoAbyssDefine.EquipViewAttributeData equipViewAttributeData2 = new DangoAbyssDefine.EquipViewAttributeData();
				equipViewAttributeData2.IsValid = true;
				equipViewAttributeData2.Tag = tag;
				list.Add(equipViewAttributeData2);
			}
			AttrListScrollData[] array2 = equipViewAttributeScrollData;
			foreach (AttrListScrollData attribute in array2)
			{
				DangoAbyssDefine.EquipViewAttributeData equipViewAttributeData3 = new DangoAbyssDefine.EquipViewAttributeData();
				equipViewAttributeData3.IsValid = true;
				equipViewAttributeData3.Attribute = attribute;
				list.Add(equipViewAttributeData3);
			}
		}
		DangoAbyssDefine.EquipViewAttributeData equipViewAttributeData4 = new DangoAbyssDefine.EquipViewAttributeData();
		equipViewAttributeData4.IsValid = false;
		DangoAbyssDefine.DangoAbyssTagData[] dangoTagData2 = GetDangoTagData(roleId, DangoAbyssDefine.ETagDataGetType.InValid);
		List<DangoAbyssDefine.EquipViewAttributeData> list2 = new List<DangoAbyssDefine.EquipViewAttributeData>();
		if (dangoTagData2.Length != 0)
		{
			list2 = new List<DangoAbyssDefine.EquipViewAttributeData> { equipViewAttributeData4 };
			DangoAbyssDefine.DangoAbyssTagData[] array = dangoTagData2;
			foreach (DangoAbyssDefine.DangoAbyssTagData tag2 in array)
			{
				DangoAbyssDefine.EquipViewAttributeData equipViewAttributeData5 = new DangoAbyssDefine.EquipViewAttributeData();
				equipViewAttributeData5.IsValid = false;
				equipViewAttributeData5.Tag = tag2;
				list2.Add(equipViewAttributeData5);
			}
		}
		List<DangoAbyssDefine.EquipViewAttributeData> list3 = new List<DangoAbyssDefine.EquipViewAttributeData>(list2);
		list3.AddRange(list);
		return list3;
	}

	private bool GetSameIdDataInList(List<DangoAbyssDefine.EquipViewAttributeData> dataList, int checkId, float checkValue, bool isTag)
	{
		foreach (DangoAbyssDefine.EquipViewAttributeData data in dataList)
		{
			int? num = data.Tag?.TagId;
			int? num2 = data.Attribute?.Id;
			if (!isTag && num2 == checkId)
			{
				return data.Attribute?.AddValue == (double)checkValue;
			}
			if (isTag && num == checkId)
			{
				return (float?)data.Tag?.Value == checkValue;
			}
		}
		return false;
	}

	public List<DangoAbyssDefine.EquipViewAttributeData> SetEquipViewAttributeType(List<DangoAbyssDefine.EquipViewAttributeData> oldList, List<DangoAbyssDefine.EquipViewAttributeData> newList)
	{
		foreach (DangoAbyssDefine.EquipViewAttributeData @new in newList)
		{
			@new.IsChange = false;
			if (@new.Attribute != null || @new.Tag != null)
			{
				int checkId = 0;
				bool isTag = false;
				float checkValue = 0f;
				if (@new.Attribute != null)
				{
					checkId = @new.Attribute.Id;
					isTag = false;
					checkValue = (float)@new.Attribute.AddValue;
				}
				else if (@new.Tag != null)
				{
					checkId = @new.Tag.TagId;
					isTag = true;
					checkValue = @new.Tag.Value;
				}
				bool sameIdDataInList = GetSameIdDataInList(oldList, checkId, checkValue, isTag);
				@new.IsChange = !sameIdDataInList;
			}
		}
		return newList;
	}

	public string? GetSlotTypeTextIdBySlotIndex(int slotIndex)
	{
		DangoAbyssDefine.ESlotType slotTypeByIndex = DangoAbyssConfig.Instance.GetSlotTypeByIndex(slotIndex);
		if (DangoAbyssDefine.textSlotType.TryGetValue(slotTypeByIndex, out string value))
		{
			return value;
		}
		return null;
	}

	public AbyssPluginItemInfo[] GetPluginItemListBySlotIndex(int slotIndex)
	{
		DangoAbyssDefine.ESlotType slotTypeByIndex = DangoAbyssConfig.Instance.GetSlotTypeByIndex(slotIndex);
		return Instance.GetPluginItemListByType(slotTypeByIndex);
	}

	public bool GetIfSlotTypeChange(int slotIndexOld, int slotIndexNew)
	{
		if (slotIndexOld < 0)
		{
			return true;
		}
		DangoAbyssDefine.ESlotType slotTypeByIndex = DangoAbyssConfig.Instance.GetSlotTypeByIndex(slotIndexOld);
		DangoAbyssDefine.ESlotType slotTypeByIndex2 = DangoAbyssConfig.Instance.GetSlotTypeByIndex(slotIndexNew);
		return slotTypeByIndex != slotTypeByIndex2;
	}

	public int GetPluginItemPackageCapacity()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		InventoryDefine.EItemMainTypeId itemTypeId = InventoryDefine.EItemMainTypeId.DangoPluginItem;
		ItemMainType value = InventoryConfig.Instance.GetItemMainTypeConfig((int)itemTypeId).Value;
		int packageId = value.PackageId;
		PackageCapacity value2 = InventoryConfig.Instance.GetPackageConfig(packageId).Value;
		return value2.Capacity;
	}

	public void SaveFormationSelectRole(int challengeId, List<int> roleId)
	{
		Dictionary<int, int[]> dictionary = LocalStorage.GetPlayer<Dictionary<int, int[]>>(ELocalStoragePlayerKey.AbyssSelectRole) ?? new Dictionary<int, int[]>();
		dictionary[challengeId] = roleId.ToArray();
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.AbyssSelectRole, dictionary);
	}

	public int[] GetFormationSelectRoleList(int challengeId)
	{
		if ((LocalStorage.GetPlayer<Dictionary<int, int[]>>(ELocalStoragePlayerKey.AbyssSelectRole) ?? new Dictionary<int, int[]>()).TryGetValue(challengeId, out var value))
		{
			return value;
		}
		return Array.Empty<int>();
	}

	public bool GetDangoIfLock(int roleId)
	{
		return GetDangoAbyssRoleData(roleId)?.GetIfLock() ?? true;
	}

	public bool GetDangoDevelopRedDot()
	{
		if (!GetDangoNewRedDot())
		{
			return GetDangoLevelUpRedDot(true);
		}
		return true;
	}

	public bool GetDangoRoleRedDot(int roleId)
	{
		if (!GetDangoNewRedDotById(roleId))
		{
			return GetDangoLevelUpRedDotById(roleId, true);
		}
		return true;
	}

	public bool GetDangoFormationNewRedDot()
	{
		AbyssDangoRoleData[] allDangoList = GetAllDangoList();
		foreach (AbyssDangoRoleData abyssDangoRoleData in allDangoList)
		{
			if (GetDangoFormationNewRoleRedDot(abyssDangoRoleData.GetId()))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetDangoFormationNewRoleRedDot(int roleId)
	{
		return GetDangoFormationNewRedDotById(roleId);
	}

	public bool GetDangoNewRedDot()
	{
		AbyssDangoRoleData[] allDangoList = GetAllDangoList();
		foreach (AbyssDangoRoleData abyssDangoRoleData in allDangoList)
		{
			if (GetDangoNewRedDotById(abyssDangoRoleData.GetId()))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetDangoNewRedDotById(int roleId)
	{
		if (GetDangoAbyssRoleData(roleId) != null && GetDangoIfNew(roleId))
		{
			return true;
		}
		return false;
	}

	public bool GetDangoFormationNewRedDotById(int roleId)
	{
		if (GetDangoAbyssRoleData(roleId) != null && GetDangoFormationIfNew(roleId))
		{
			return true;
		}
		return false;
	}

	public void SetDangoHasCheck(int roleId)
	{
		SetDangoIfNew(roleId, ifNew: false);
		SetDangoLevelCheck(roleId);
	}

	public void SetDangoIfNew(int roleId, bool ifNew)
	{
		AbyssDangoRoleData dangoAbyssRoleData = GetDangoAbyssRoleData(roleId);
		if (dangoAbyssRoleData != null && !dangoAbyssRoleData.GetIfLock())
		{
			ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.AbyssDangoRoleNew, (EClientStorageSystemIdType)98);
			ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)98) as ServerStorageSet;
			if (ifNew)
			{
				serverStorageSet.Add(roleId);
			}
			else
			{
				serverStorageSet.Remove(roleId);
			}
		}
	}

	public bool GetDangoIfNew(int roleId)
	{
		AbyssDangoRoleData dangoAbyssRoleData = GetDangoAbyssRoleData(roleId);
		if (dangoAbyssRoleData != null && !dangoAbyssRoleData.GetIfLock())
		{
			ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.AbyssDangoRoleNew, (EClientStorageSystemIdType)98);
			return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)98) as ServerStorageSet).Has(roleId);
		}
		return false;
	}

	public bool GetAbyssDangoEnterNew()
	{
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.AbyssDangoEnterNew, (EClientStorageSystemIdType)101);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)101) as ServerStorageBoolean).Get() ?? true;
	}

	public void SetAbyssDangoEnterNew(bool ifNew)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)101) as ServerStorageBoolean).Set(ifNew);
	}

	public void SetDangoFormationIfNew(int dangoId, bool ifNew)
	{
		if (GetDangoAbyssRoleData(dangoId) != null)
		{
			ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.AbyssDangoFormationNew, (EClientStorageSystemIdType)99);
			ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)99) as ServerStorageSet;
			if (ifNew)
			{
				serverStorageSet.Add(dangoId);
			}
			else
			{
				serverStorageSet.Remove(dangoId);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshAbyssDangoRedDot, dangoId);
	}

	public bool GetDangoFormationIfNew(int dangoId)
	{
		if (GetDangoAbyssRoleData(dangoId) != null)
		{
			ServerStorageUtil.OverrideLocalBoolMapToServerSet(ELocalStoragePlayerKey.AbyssDangoFormationNew, (EClientStorageSystemIdType)99);
			return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)99) as ServerStorageSet).Has(dangoId);
		}
		return false;
	}

	public void SetDangoLevelCheck(int roleId)
	{
		AbyssDangoRoleData dangoAbyssRoleData = GetDangoAbyssRoleData(roleId);
		bool dangoLevelUpRedDotById = GetDangoLevelUpRedDotById(roleId, false);
		if (dangoAbyssRoleData != null && dangoLevelUpRedDotById)
		{
			int value = dangoAbyssRoleData.GetLevel() + 1;
			ServerStorageUtil.OverrideLocalMapToServerMap(ELocalStoragePlayerKey.AbyssDangoLevelCheck, (EClientStorageSystemIdType)100);
			(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)100) as ServerStorageMap).Set(roleId, value);
		}
	}

	public int GetDangoLastCheckLevel(int roleId)
	{
		ServerStorageUtil.OverrideLocalMapToServerMap(ELocalStoragePlayerKey.AbyssDangoLevelCheck, (EClientStorageSystemIdType)100);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)100) as ServerStorageMap).Get(roleId) ?? 1;
	}

	public bool GetDangoLevelUpRedDot(bool? needCheck = null)
	{
		AbyssDangoRoleData[] allDangoList = GetAllDangoList();
		foreach (AbyssDangoRoleData abyssDangoRoleData in allDangoList)
		{
			if (GetDangoLevelUpRedDotById(abyssDangoRoleData.GetId(), needCheck))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetDangoLevelUpRedDotById(int roleId, bool? needCheck = null)
	{
		AbyssDangoRoleData dangoAbyssRoleData = GetDangoAbyssRoleData(roleId);
		if (dangoAbyssRoleData == null || dangoAbyssRoleData.GetIfLock())
		{
			return false;
		}
		bool ifCanLevelUp = dangoAbyssRoleData.GetIfCanLevelUp();
		bool ifLevelUpEnough = dangoAbyssRoleData.GetIfLevelUpEnough();
		if (ifCanLevelUp & ifLevelUpEnough)
		{
			if (needCheck != true)
			{
				return true;
			}
			return GetDangoLastCheckLevel(roleId) < dangoAbyssRoleData.GetLevel() + 1;
		}
		return false;
	}

	public Dictionary<int, int> GetRecoverySelectionCountMap(List<ISelectedData> dataList)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (ISelectedData data in dataList)
		{
			Nullable pluginItemConfigByIncId = GetPluginItemConfigByIncId(data.IncId);
			if (pluginItemConfigByIncId.HasValue)
			{
				AbyssItem value = pluginItemConfigByIncId.Value;
				int qualityId = value.QualityId;
				if (dictionary.ContainsKey(qualityId))
				{
					dictionary[qualityId]++;
				}
				else
				{
					dictionary[qualityId] = 1;
				}
			}
		}
		return dictionary;
	}

	public Dictionary<int, int> GetRecoveryTimesCountMap(Dictionary<int, int> qualityMap)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in qualityMap)
		{
			double num = Math.Floor((double)item.Value / 1.0);
			dictionary[item.Key] = (int)num;
		}
		return dictionary;
	}

	public int GetRecoveryTimesCountAll(Dictionary<int, int> qualityMap)
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in qualityMap)
		{
			num += (int)Math.Floor((double)item.Value / 1.0);
		}
		return num;
	}

	public Dictionary<int, int> GetRecoveryRewardItemMap(Dictionary<int, int> timesMap)
	{
		//IL_00c0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, int> item in timesMap)
		{
			int value = item.Value;
			int key = item.Key;
			if (value <= 0)
			{
				continue;
			}
			Nullable abyssSynthesisByQualityId = DangoAbyssConfig.Instance.GetAbyssSynthesisByQualityId(key);
			if (!abyssSynthesisByQualityId.HasValue)
			{
				continue;
			}
			int num = 0;
			while (true)
			{
				int num2 = num;
				AbyssSynthesis value2 = abyssSynthesisByQualityId.Value;
				if (num2 >= value2.DecomposeInfoLength)
				{
					break;
				}
				value2 = abyssSynthesisByQualityId.Value;
				Nullable val = value2.DecomposeInfo(num);
				DicIntInt value3 = val.Value;
				int key2 = value3.Key;
				value3 = val.Value;
				int value4 = value3.Value;
				if (dictionary.ContainsKey(key2))
				{
					dictionary[key2] += value * value4;
				}
				else
				{
					dictionary[key2] = value * value4;
				}
				num++;
			}
		}
		return dictionary;
	}

	public bool GetRecoveryAvailable()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int currentLastFinishChallengeId = GetCurrentOpenAbyssActivityData().GetCurrentLastFinishChallengeId();
		Nullable dangoAbyssInstById = DangoAbyssConfig.Instance.GetDangoAbyssInstById(currentLastFinishChallengeId);
		if (!dangoAbyssInstById.HasValue)
		{
			return false;
		}
		AbyssInst value = dangoAbyssInstById.Value;
		return value.AbyssSynthesisEntr;
	}

	public bool GetRankOpen()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int currentLastFinishChallengeId = GetCurrentOpenAbyssActivityData().GetCurrentLastFinishChallengeId();
		Nullable dangoAbyssInstById = DangoAbyssConfig.Instance.GetDangoAbyssInstById(currentLastFinishChallengeId);
		if (!dangoAbyssInstById.HasValue)
		{
			return false;
		}
		AbyssInst value = dangoAbyssInstById.Value;
		return value.AbyssRank;
	}

	public int GetMainHonorRank(IReadOnlyList<IAbyssDescData> dataList, bool addRank = false)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (dataList.Count == 0)
		{
			return 0;
		}
		int id = dataList[0].Id;
		int count = dataList[0].Count;
		AbyssSettle value = DangoAbyssConfig.Instance.GetAbyssSettleById(id).Value;
		Dictionary<int, string> dictionary = value.Title();
		int num = (addRank ? (-1) : 3);
		foreach (KeyValuePair<int, string> item in dictionary)
		{
			if (count >= item.Key)
			{
				num = ((!addRank) ? (num - 1) : (num + 1));
			}
		}
		return Math.Max(0, Math.Min(2, num));
	}

	public ItemTipsParam GetPluginItemTipsData(int itemId, int incId, int? slotIndex = null, int? dangoId = null)
	{
		DangoExtraParam extraParam = new DangoExtraParam
		{
			DangoId = (dangoId ?? (-1)),
			SlotIndex = (slotIndex ?? (-1))
		};
		return new ItemTipsParam
		{
			ItemId = itemId,
			ItemUid = incId,
			ExtraParam = extraParam
		};
	}

	public string GetSkillDescByDangoId(int dangoId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Nullable dangoRoleById = DangoAbyssConfig.Instance.GetDangoRoleById(dangoId);
		if (!dangoRoleById.HasValue)
		{
			return "";
		}
		AbyssLittleRole value = dangoRoleById.Value;
		int phantomItemId = value.PhantomItemId;
		Nullable phantomItemById = PhantomBattleConfig.Instance.GetPhantomItemById(phantomItemId);
		PhantomBattleConfig instance = PhantomBattleConfig.Instance;
		PhantomItem value2 = phantomItemById.Value;
		return instance.GetPhantomSkillDescStringBySkillIdAndQuality(value2.SkillId);
	}

	public bool GetDangoUpAvailable()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int currentLastFinishChallengeId = GetCurrentOpenAbyssActivityData().GetCurrentLastFinishChallengeId();
		Nullable dangoAbyssInstById = DangoAbyssConfig.Instance.GetDangoAbyssInstById(currentLastFinishChallengeId);
		if (!dangoAbyssInstById.HasValue)
		{
			return false;
		}
		AbyssInst value = dangoAbyssInstById.Value;
		return value.AbyssDevelopEntr;
	}

	public bool GetShopAvailable()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int currentLastFinishChallengeId = GetCurrentOpenAbyssActivityData().GetCurrentLastFinishChallengeId();
		Nullable dangoAbyssInstById = DangoAbyssConfig.Instance.GetDangoAbyssInstById(currentLastFinishChallengeId);
		if (!dangoAbyssInstById.HasValue)
		{
			return false;
		}
		AbyssInst value = dangoAbyssInstById.Value;
		return value.AbyssStoreEntr;
	}

	public AbyssRewardInfo? GetRewardInfoById(int rewardId)
	{
		return GetCurrentOpenAbyssActivityData()?.GetRewardInfoById(rewardId);
	}

	public void SetLikeRecord(IEnumerable<AbyssLikeRecord> data)
	{
		List<DangoAbyssDefine.IAbyssLikeRecord> list = new List<DangoAbyssDefine.IAbyssLikeRecord>();
		foreach (AbyssLikeRecord datum in data)
		{
			DangoAbyssDefine.IAbyssLikeRecord item = new DangoAbyssDefine.IAbyssLikeRecord
			{
				PlayerId = datum.PlayerId,
				LikedPlayerIdList = new List<int>((IEnumerable<int>)datum.LikedPlayerId)
			};
			list.Add(item);
		}
		AbyssLikedRecord = list.ToArray();
	}

	public bool GetPlayerIfLikePlayer(int playerId, int targetPlayerId)
	{
		if (playerId == targetPlayerId)
		{
			return true;
		}
		DangoAbyssDefine.IAbyssLikeRecord[] abyssLikedRecord = AbyssLikedRecord;
		foreach (DangoAbyssDefine.IAbyssLikeRecord abyssLikeRecord in abyssLikedRecord)
		{
			if (abyssLikeRecord.PlayerId != targetPlayerId)
			{
				continue;
			}
			foreach (int likedPlayerId in abyssLikeRecord.LikedPlayerIdList)
			{
				if (likedPlayerId == playerId)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsChallengeFinish()
	{
		return ChallengeFinish;
	}

	public static DangoAbyssModel GetOrCreateInstance()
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
		_Instance = new DangoAbyssModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static DangoAbyssModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
