using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.AdventureGuide;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;

[Model(0)]
public class TowerModel : ModelBase
{
	public const int FLOOR_STAR = 3;

	public const string FINISH_COLOR = "#FFD12F";

	public const string NORMOL_COLOR = "#ECE5D8";

	public const string LOCK_COLOR = "#ADADAD";

	public const int TOWER_LOOP_ACTIVITY_ID = 100300002;

	public long? TowerBeginTime;

	public long? TowerEndTime;

	public int CurrentSeason = -1;

	public int DataSeason;

	public int CurrentSelectDifficulties = -1;

	public int CurrentTowerId = -1;

	public List<int>? CurrentTowerFormation;

	public bool NeedChangeFormation;

	public TowerFloorInfo? CurrentNotConfirmedFloor;

	public int NeedOpenConfirmViewTowerId = -1;

	public bool NeedOpenConfirmView;

	public int CurrentSelectFloor = -1;

	public Dictionary<int, Dictionary<int, int>> RoleDifficultyFormationMap = new Dictionary<int, Dictionary<int, int>>();

	public TowerRecommendFormation[]? RecommendFormation;

	public bool CurrentTowerLock;

	public int DefaultFloor = -1;

	private int MaxRoleCost;

	public int TowerGuideDelayTime;

	public int TowerSettlementDelayTime;

	private readonly Dictionary<int, TowerFloorInfo> TowerInfoMap = new Dictionary<int, TowerFloorInfo>();

	private Dictionary<int, TowerFloorInfo>? TowerInfoMapHandle;

	private int SeasonHandle = -1;

	private readonly Dictionary<int, List<TowerReward>> TowerDifficultiesRewardMap = new Dictionary<int, List<TowerReward>>();

	private readonly Dictionary<int, int> TowerDifficultiesMaxStarMap = new Dictionary<int, int>();

	private Dictionary<int, int>? TowerDifficultiesMaxStarMapHandle;

	public bool NeedOpenReviveView;

	public int MaxUnlockDifficulty;

	public int QuickPassId;

	public bool IsWaitTowerStart;

	public bool IsWaitTowerSettlement;

	private static TowerModel? _Instance;

	public static TowerModel Instance => _Instance;

	protected override bool OnInit()
	{
		MaxRoleCost = ConfigCommonParamById.GetIntConfig("TowerRoleTotalCost").Value;
		TowerGuideDelayTime = ConfigCommonParamById.GetIntConfig("TowerGuideDelayTime").Value;
		TowerSettlementDelayTime = ConfigCommonParamById.GetIntConfig("TowerSettleDelayTime").Value;
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		CurrentSelectFloor = -1;
		return true;
	}

	private void InitReward()
	{
		SetDifficultyReward(1, null);
		SetDifficultyReward(2, null);
		SetDifficultyReward(3, null);
		SetDifficultyReward(4, null);
	}

	public void RefreshTowerInfo(TowerInfo towerInfo)
	{
		TowerBeginTime = towerInfo.BeginTime;
		TowerEndTime = towerInfo.EndTime;
		MaxUnlockDifficulty = towerInfo.MaxUnlockDifficulty;
		QuickPassId = towerInfo.QuickPassId;
		if (CurrentSeason != towerInfo.CurrentSeason)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, 100300002);
		}
		CurrentSeason = towerInfo.CurrentSeason;
		InitReward();
		DataSeason = towerInfo.DataSeason;
		RefreshTowerInfoByDifficulty((IList<TowerDifficultyPb>)towerInfo.TowerDifficulties);
		ReportPeriodicActivityRedAppear();
	}

	public void RefreshTowerInfoByFloor(IList<TowerFloorPb> floorInfo)
	{
		foreach (TowerFloorPb item in floorInfo)
		{
			SetInfoFormFloor(item);
		}
	}

	public void RefreshTowerInfoByDifficulty(IList<TowerDifficultyPb> difficultyInfo)
	{
		foreach (TowerDifficultyPb item in difficultyInfo)
		{
			SetDifficultyReward(item.Difficulty, (IList<int>?)item.RewardIndex);
			SetTowerInfoMapFormAreasData((IList<TowerAreaPb>)item.TowerAreas);
			TowerDifficultiesMaxStarMap[item.Difficulty] = item.MaxStar;
		}
	}

	public void DeleteVariationTowerInfo()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, TowerFloorInfo> item in TowerInfoMap)
		{
			if (item.Value.Difficulties == 3)
			{
				list.Add(item.Key);
			}
		}
		for (int i = 0; i < list.Count; i++)
		{
			TowerInfoMap.Remove(list[i]);
		}
		TowerDifficultiesRewardMap.Remove(3);
		TowerDifficultiesMaxStarMap[3] = 0;
		foreach (Dictionary<int, int> value in RoleDifficultyFormationMap.Values)
		{
			value[3] = 0;
		}
	}

	public int? GetFloorStars(int towerId)
	{
		if (TowerInfoMap.TryGetValue(towerId, out TowerFloorInfo value))
		{
			return value.Star;
		}
		return null;
	}

	public List<int>? GetFloorStarsIndex(int towerId)
	{
		if (TowerInfoMap.TryGetValue(towerId, out TowerFloorInfo value))
		{
			return value.StarIndex;
		}
		return null;
	}

	public int GetAreaStars(int difficulty, int area, bool useHandle = false)
	{
		int num = 0;
		if (!useHandle)
		{
			foreach (TowerFloorInfo value in TowerInfoMap.Values)
			{
				if (value.Difficulties == difficulty && value.Area == area)
				{
					num += value.Star;
				}
			}
		}
		else if (TowerInfoMapHandle != null)
		{
			foreach (TowerFloorInfo value2 in TowerInfoMapHandle.Values)
			{
				if (value2.Difficulties == difficulty && value2.Area == area)
				{
					num += value2.Star;
				}
			}
		}
		return num;
	}

	public int GetDifficultyMaxStars(int difficulty, bool useHandle = false)
	{
		int? num = null;
		int value2;
		if (!useHandle)
		{
			if (TowerDifficultiesMaxStarMap.TryGetValue(difficulty, out var value))
			{
				num = value;
			}
		}
		else if (TowerDifficultiesMaxStarMapHandle != null && TowerDifficultiesMaxStarMapHandle.TryGetValue(difficulty, out value2))
		{
			num = value2;
		}
		return num.GetValueOrDefault();
	}

	public int GetDifficultyStars(int difficulty)
	{
		int num = 0;
		foreach (TowerFloorInfo value in TowerInfoMap.Values)
		{
			if (value.Difficulties == difficulty)
			{
				num += value.Star;
			}
		}
		return num;
	}

	public int GetAreaAllStars(int difficulty, int area)
	{
		return 3 * TowerClimbConfig.Instance.GetAreaFloorNumber(CurrentSeason, difficulty, area);
	}

	public int GetDifficultyAllStars(int difficulty, bool useHandle = false)
	{
		return 3 * TowerClimbConfig.Instance.GetDifficultyFloorNumber(useHandle ? SeasonHandle : CurrentSeason, difficulty);
	}

	public List<TowerReward>? GetDifficultyReward(int difficulty)
	{
		if (TowerDifficultiesRewardMap.TryGetValue(difficulty, out List<TowerReward> value))
		{
			return value;
		}
		return null;
	}

	public bool GetHaveChallengeFloor(int floorId)
	{
		return TowerInfoMap.ContainsKey(floorId);
	}

	public bool GetHaveChallengeFloorAndFormation(int floorId)
	{
		if (!TowerInfoMap.TryGetValue(floorId, out TowerFloorInfo value))
		{
			return false;
		}
		if (value.Formation == null || value.Formation.Count == 0)
		{
			return false;
		}
		return true;
	}

	public TowerFloorInfo? GetFloorData(int floorId)
	{
		if (TowerInfoMap.TryGetValue(floorId, out TowerFloorInfo value))
		{
			return value;
		}
		return null;
	}

	private void SetDifficultyReward(int difficulty, IList<int>? rewardIndex)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		List<TowerReward> difficultyReward = GetDifficultyReward(difficulty);
		if (difficultyReward != null)
		{
			for (int i = 0; i < difficultyReward.Count; i++)
			{
				TowerReward towerReward = difficultyReward[i];
				towerReward.IsReceived = rewardIndex != null && Contains(rewardIndex, towerReward.Index);
			}
			return;
		}
		Nullable towerSeason = TowerClimbConfig.Instance.GetTowerSeason(CurrentSeason);
		TowerClimbConfig instance = TowerClimbConfig.Instance;
		int rewardGroup;
		if (!towerSeason.HasValue)
		{
			rewardGroup = 0;
		}
		else
		{
			TowerSeason valueOrDefault = towerSeason.GetValueOrDefault();
			rewardGroup = valueOrDefault.RewardGroup;
		}
		IReadOnlyList<IntPair> difficultyReward2 = instance.GetDifficultyReward(difficulty, rewardGroup);
		int num = difficultyReward2?.Count ?? 0;
		List<TowerReward> list = new List<TowerReward>();
		for (int j = 0; j < num; j++)
		{
			IntPair val = difficultyReward2[j];
			TowerReward towerReward2 = new TowerReward(val.Item1, val.Item2, j);
			towerReward2.IsReceived = rewardIndex != null && Contains(rewardIndex, j);
			list.Add(towerReward2);
		}
		TowerDifficultiesRewardMap[difficulty] = list;
	}

	private void SetTowerInfoMapFormAreasData(IList<TowerAreaPb> areas)
	{
		foreach (TowerAreaPb area in areas)
		{
			foreach (TowerFloorPb towerFloor in area.TowerFloors)
			{
				SetInfoFormFloor(towerFloor);
			}
		}
	}

	private void SetInfoFormFloor(TowerFloorPb floorData)
	{
		if (TowerInfoMap.TryGetValue(floorData.TowerConfigId, out TowerFloorInfo value))
		{
			value.Star = floorData.Star;
			value.StarIndex = new List<int>((IEnumerable<int>)floorData.StarIndex);
			value.IsQuickPass = floorData.IsQuickPass;
			if (value.Formation != null)
			{
				for (int i = 0; i < value.Formation.Count; i++)
				{
					TowerRolePb val = value.Formation[i];
					ReduceRoleFormationCost(val.RoleId, value.Difficulties, value.Cost);
				}
			}
			value.Formation = new List<TowerRolePb>((IEnumerable<TowerRolePb>)floorData.Formation);
		}
		else
		{
			value = new TowerFloorInfo(floorData.TowerConfigId, floorData.Star, new List<TowerRolePb>((IEnumerable<TowerRolePb>)floorData.Formation), new List<int>((IEnumerable<int>)floorData.StarIndex), floorData.IsQuickPass);
			TowerInfoMap[floorData.TowerConfigId] = value;
			EventSystem.Instance.Emit(EEventName.OnTowerRecordUpdate, floorData.TowerConfigId, value.Difficulties);
		}
		if (value.Formation != null)
		{
			for (int j = 0; j < value.Formation.Count; j++)
			{
				TowerRolePb val2 = value.Formation[j];
				AddRoleFormationCost(val2.RoleId, value.Difficulties, value.Cost);
			}
		}
	}

	private void AddRoleFormationCost(int roleId, int difficulty, int cost)
	{
		if (!RoleDifficultyFormationMap.TryGetValue(roleId, out Dictionary<int, int> value))
		{
			value = new Dictionary<int, int>();
		}
		if (value.TryGetValue(difficulty, out var value2))
		{
			value2 += cost;
			value[difficulty] = value2;
		}
		else
		{
			value[difficulty] = cost;
		}
		RoleDifficultyFormationMap[roleId] = value;
	}

	public void ReduceRoleFormationCost(int roleId, int difficulty, int cost)
	{
		if (RoleDifficultyFormationMap.TryGetValue(roleId, out Dictionary<int, int> value) && value.TryGetValue(difficulty, out var value2) && value2 != 0)
		{
			value2 -= cost;
			value[difficulty] = value2;
		}
	}

	public (int, int) GetDifficultyProgress(int difficultId)
	{
		int[] difficultyAllFloor = TowerClimbConfig.Instance.GetDifficultyAllFloor(CurrentSeason, difficultId);
		int num = 0;
		foreach (int key in difficultyAllFloor)
		{
			if (TowerInfoMap.ContainsKey(key))
			{
				num++;
			}
		}
		return (num, difficultyAllFloor.Length);
	}

	public bool GetDifficultyIsClear(int currentDifficulty)
	{
		if (MaxUnlockDifficulty > currentDifficulty)
		{
			return true;
		}
		int[] difficultyAllFloor = TowerClimbConfig.Instance.GetDifficultyAllFloor(CurrentSeason, currentDifficulty);
		foreach (int key in difficultyAllFloor)
		{
			if (!TowerInfoMap.ContainsKey(key))
			{
				return false;
			}
		}
		return true;
	}

	public int GetMaxDifficulty()
	{
		if (!GetDifficultyIsClear(1))
		{
			return 1;
		}
		if (!GetDifficultyIsClear(2))
		{
			return 2;
		}
		if (GetDifficultyRewardProgress(3) != 1f)
		{
			return 3;
		}
		if (GetDifficultyRewardProgress(4) != 1f)
		{
			return 4;
		}
		return 3;
	}

	public int[] GetDifficultyAllAreaFirstFloor(int difficulty, bool useHandle = false)
	{
		return TowerClimbConfig.Instance.GetDifficultyAllAreaFirstFloor(useHandle ? SeasonHandle : CurrentSeason, difficulty);
	}

	public int[] GetDifficultyAreaAllFloor(int difficulty, int area)
	{
		return TowerClimbConfig.Instance.GetDifficultyAreaAllFloor(CurrentSeason, difficulty, area);
	}

	public int[] GetDifficultyAllFloor(int difficulty)
	{
		return TowerClimbConfig.Instance.GetDifficultyAllFloor(CurrentSeason, difficulty);
	}

	public bool GetFloorIsUnlock(int towerId)
	{
		if (GetHaveChallengeFloor(towerId))
		{
			return true;
		}
		int lastFloorInArea = TowerClimbConfig.Instance.GetLastFloorInArea(towerId);
		if (lastFloorInArea == 0)
		{
			return true;
		}
		return GetHaveChallengeFloor(lastFloorInArea);
	}

	public int GetRoleRemainCost(int roleId, int difficulty)
	{
		if (!RoleDifficultyFormationMap.TryGetValue(roleId, out Dictionary<int, int> value))
		{
			return MaxRoleCost;
		}
		if (!value.TryGetValue(difficulty, out var value2))
		{
			return MaxRoleCost;
		}
		return MaxRoleCost - value2;
	}

	public bool GetFloorIncludeRole(int roleId, int towerId)
	{
		if (!TowerInfoMap.TryGetValue(towerId, out TowerFloorInfo value))
		{
			return false;
		}
		if (value.Formation == null)
		{
			return false;
		}
		for (int i = 0; i < value.Formation.Count; i++)
		{
			if (value.Formation[i].RoleId == roleId)
			{
				return true;
			}
		}
		return false;
	}

	public void OpenTowerFormationView(int towerId)
	{
		CurrentSelectFloor = towerId;
		UiManager.Instance.OpenView(EUiViewName.TowerChallengeFormationView, towerId);
	}

	public bool IsOpenFloorFormation()
	{
		return CurrentSelectFloor != -1;
	}

	public string GetCurrentFloorName()
	{
		return GetFloorNameById(CurrentTowerId);
	}

	public string GetFloorNameById(int towerId)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(TextConfig.Instance.GetTextContentIdById("TowerAreaFloor"), (string)null);
		TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(towerId).Value;
		string localTextNew2 = ConfigMultiTextLang.GetLocalTextNew(value.AreaName, (string)null);
		return localTextNew.Replace("{0}", localTextNew2).Replace("{1}", value.Floor.ToString() ?? "");
	}

	public List<int> GetFloorFormation(int towerId)
	{
		List<int> list = new List<int>();
		if (!TowerInfoMap.TryGetValue(towerId, out TowerFloorInfo value) || value.Formation == null)
		{
			return list;
		}
		for (int i = 0; i < value.Formation.Count; i++)
		{
			list.Add(value.Formation[i].RoleId);
		}
		return list;
	}

	public void SaveNeedOpenConfirmView()
	{
		NeedOpenConfirmViewTowerId = CurrentTowerId;
		NeedOpenConfirmView = true;
	}

	public void ClearNotConfirmedData()
	{
		NeedOpenConfirmViewTowerId = -1;
		NeedOpenConfirmView = false;
		CurrentNotConfirmedFloor = null;
	}

	public void OpenReviewView()
	{
		if (NeedOpenReviveView)
		{
			NeedOpenReviveView = false;
			if (GetDifficultyMaxStars(3, useHandle: true) > 0)
			{
				UiManager.Instance.OpenView(EUiViewName.TowerReviewView);
			}
			DataSeason = CurrentSeason;
		}
	}

	public void SaveHandleData()
	{
		TowerInfoMapHandle = new Dictionary<int, TowerFloorInfo>(TowerInfoMap);
		TowerDifficultiesMaxStarMapHandle = new Dictionary<int, int>(TowerDifficultiesMaxStarMap);
		SeasonHandle = DataSeason;
	}

	public void ClearHandleData()
	{
		TowerInfoMapHandle?.Clear();
		TowerInfoMapHandle = null;
		TowerDifficultiesMaxStarMapHandle?.Clear();
		TowerDifficultiesMaxStarMapHandle = null;
		SeasonHandle = -1;
	}

	public bool CheckInTower()
	{
		return CurrentTowerId != -1;
	}

	public ICountDown GetSeasonCountDownData()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		double num = (double)MathUtils.Instance.LongToNumber(TowerEndTime.GetValueOrDefault()) - TimeUtil.Instance.GetServerTime();
		if (num <= 1.0)
		{
			num = 1.0;
		}
		ETimeType value = (ETimeType)((num >= 86400.0) ? 3 : ((!(num >= 3600.0)) ? 1 : 2));
		ETimeType value2 = (ETimeType)((num >= 86400.0) ? 2 : ((num >= 3600.0) ? 1 : 0));
		return TimeUtil.Instance.GetCountDownDataFormat2(num, value, value2);
	}

	public bool CanGetReward()
	{
		List<TowerReward> difficultyReward = GetDifficultyReward(CurrentSelectDifficulties);
		if (difficultyReward == null)
		{
			return false;
		}
		int difficultyMaxStars = GetDifficultyMaxStars(CurrentSelectDifficulties);
		for (int i = 0; i < difficultyReward.Count; i++)
		{
			TowerReward towerReward = difficultyReward[i];
			if (difficultyMaxStars >= towerReward.Target && towerReward.IsReceived == false)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanGetRewardByDifficulties(int difficultId)
	{
		List<TowerReward> difficultyReward = GetDifficultyReward(difficultId);
		if (difficultyReward == null)
		{
			return false;
		}
		int difficultyMaxStars = GetDifficultyMaxStars(difficultId);
		for (int i = 0; i < difficultyReward.Count; i++)
		{
			TowerReward towerReward = difficultyReward[i];
			if (difficultyMaxStars >= towerReward.Target && towerReward.IsReceived == false)
			{
				return true;
			}
		}
		return false;
	}

	public bool CanGetRewardAllDifficulties()
	{
		for (int i = 1; i <= 3; i++)
		{
			List<TowerReward> difficultyReward = GetDifficultyReward(i);
			int difficultyMaxStars = GetDifficultyMaxStars(i);
			if (difficultyReward == null)
			{
				continue;
			}
			for (int j = 0; j < difficultyReward.Count; j++)
			{
				TowerReward towerReward = difficultyReward[j];
				if (difficultyMaxStars >= towerReward.Target && towerReward.IsReceived == false)
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool IsRewardAllFinished(int? difficultId = null)
	{
		int difficulty = difficultId ?? CurrentSelectDifficulties;
		List<TowerReward> difficultyReward = GetDifficultyReward(difficulty);
		if (difficultyReward == null)
		{
			return true;
		}
		for (int i = 0; i < difficultyReward.Count; i++)
		{
			if (difficultyReward[i].IsReceived == false)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsRoleCostEnough(int roleId)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		if (GetFloorIncludeRole(roleId, CurrentSelectFloor))
		{
			return true;
		}
		int roleRemainCost = GetRoleRemainCost(roleId, CurrentSelectDifficulties);
		Nullable towerInfo = TowerClimbConfig.Instance.GetTowerInfo(CurrentSelectFloor);
		int? num;
		if (!towerInfo.HasValue)
		{
			num = null;
		}
		else
		{
			TowerConfig valueOrDefault = towerInfo.GetValueOrDefault();
			num = valueOrDefault.Cost;
		}
		int? num2 = num;
		return roleRemainCost >= num2.GetValueOrDefault();
	}

	public bool GetIsInOnceTower()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		TowerConfig value = TowerClimbConfig.Instance.GetTowerInfo(CurrentTowerId).Value;
		if (value.Difficulty == 1 || value.Difficulty == 2)
		{
			return true;
		}
		return false;
	}

	public float GetDifficultyRewardProgress(int difficulty)
	{
		List<TowerReward> difficultyReward = GetDifficultyReward(difficulty);
		int num = 0;
		for (int i = 0; i < (difficultyReward?.Count ?? 0); i++)
		{
			if (difficultyReward[i].IsReceived == true)
			{
				num++;
			}
		}
		return (float)num / (float)(difficultyReward?.Count ?? 1);
	}

	public bool GetOverLockHasShow()
	{
		bool? flag = (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)5) as ServerStorageBoolean).Get();
		if (flag != true)
		{
			flag = LocalStorage.GetPlayer(ELocalStoragePlayerKey.TowerOverLockArea, defaultValue: false);
		}
		return flag == true;
	}

	public void SetOverLockHasShow()
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)5) as ServerStorageBoolean).Set(true);
	}

	public int GetLoopTowerIsClickSeason()
	{
		ServerStorageUtil.OverrideLocalNumberToServerNumber(ELocalStoragePlayerKey.LoopTowerIsClickSeason, (EClientStorageSystemIdType)3);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)3) as ServerStorageNumber).Get() ?? (-1);
	}

	public void SetLoopTowerIsClickSeason(int season)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)3) as ServerStorageNumber).Set(season);
		EventSystem.Instance.Emit(EEventName.RedDotAdventurePeriodicityTabUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, 100300002);
	}

	public bool GetLoopTowerIsClickShop()
	{
		ServerStorageUtil.OverrideLocalBooleanToServerBoolean(ELocalStoragePlayerKey.LoopTowerIsClickShop, (EClientStorageSystemIdType)4);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)4) as ServerStorageBoolean).Get() == true;
	}

	public void SetLoopTowerIsClickShop(bool click)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)4) as ServerStorageBoolean).Set(click);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, 100300002);
	}

	public int[]? GetRewardIdsByDifficulties(int difficultId, bool isCanReceive)
	{
		List<TowerReward> difficultyReward = GetDifficultyReward(difficultId);
		if (difficultyReward == null)
		{
			return null;
		}
		int difficultyMaxStars = GetDifficultyMaxStars(difficultId);
		List<int> list = new List<int>();
		for (int i = 0; i < difficultyReward.Count; i++)
		{
			TowerReward towerReward = difficultyReward[i];
			if (isCanReceive)
			{
				if (difficultyMaxStars >= towerReward.Target && towerReward.IsReceived == false)
				{
					list.Add(towerReward.RewardId);
				}
			}
			else if (towerReward.IsReceived == true)
			{
				list.Add(towerReward.RewardId);
			}
		}
		return list.ToArray();
	}

	private void ReportPeriodicActivityRedAppear()
	{
		if (ActivityModel.Instance.GetActivityById(100300002) is ActivityLoopTowerData { RedPointShowState: not false })
		{
			AdventureGuideModel.Instance?.ReportPeriodicActivityRedAppear(EDungeonSubType.LoopTower);
		}
	}

	private bool Contains(IList<int> list, int value)
	{
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i] == value)
			{
				return true;
			}
		}
		return false;
	}

	public static TowerModel GetOrCreateInstance()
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
		_Instance = new TowerModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static TowerModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
