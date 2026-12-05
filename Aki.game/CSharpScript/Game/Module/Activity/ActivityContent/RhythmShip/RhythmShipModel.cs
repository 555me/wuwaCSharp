using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;

[Model(0)]
public class RhythmShipModel : ModelBase
{
	public int ActivityId;

	public int RhythmShipLevelId;

	public int RhythmShipSubLevelId;

	public int RhythmShipLevelRole;

	public int LocalCalibrationValue;

	public Dictionary<int, List<int>> LevelSubLevelInfoMap = new Dictionary<int, List<int>>();

	public Dictionary<int, RhythmSubLevelPb> MainLineSubLevelInfoMap = new Dictionary<int, RhythmSubLevelPb>();

	public Action OpenKeyHelpView = () =>
	{
		UiManager.Instance.OpenView(EUiViewName.RhythmShipSetTipsView);
	};

	private static RhythmShipModel? _Instance;

	public RhythmShipData? ActivityData
	{
		get
		{
			ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(ActivityId);
			if (activityById == null)
			{
				return null;
			}
			return activityById as RhythmShipData;
		}
	}

	public static RhythmShipModel Instance => _Instance;

	protected override bool OnInit()
	{
		foreach (int item in RhythmShipConfig.Instance.GetRhythmShipPlanetIdListByType(2, 0))
		{
			foreach (int item2 in RhythmShipConfig.Instance.GetRhythmShipLevelIdListByPlanet(item))
			{
				List<int> value = RhythmShipConfig.Instance.GetRhythmShipSubLevelIdByLevelId(item2) ?? new List<int>();
				LevelSubLevelInfoMap[item2] = value;
			}
		}
		return true;
	}

	public void InitLocalCalibrationValue()
	{
		LocalCalibrationValue = LocalStorage.GetPlayer(ELocalStoragePlayerKey.RhythmShipLocalCalibrationValue, 0);
	}

	public void InitMainLinePlanetInfo(RhythmShipPlanetPb planetInfo)
	{
		foreach (RhythmShipLevelPb item in planetInfo.RhythmShipLevelPb)
		{
			foreach (RhythmSubLevelPb item2 in item.RhythmSubLevelPb)
			{
				MainLineSubLevelInfoMap[item2.SubLevelId] = item2;
			}
		}
	}

	public List<int> GetAllCanGetRewardTaskByType(RhythmTaskTypePb type, int tabNumber)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Invalid comparison between Unknown and I4
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ConditionTask> item in ((int)type == 0) ? activityData.TaskInfoMap : activityData.LimitTaskInfoMap)
		{
			int key = item.Key;
			ConditionTask value = item.Value;
			Nullable rhythmShipTaskById = RhythmShipConfig.Instance.GetRhythmShipTaskById(key);
			if ((int)value.Status == 1)
			{
				RhythmTask value2 = rhythmShipTaskById.Value;
				if (value2.TaskTab == tabNumber)
				{
					list.Add(value.Id);
				}
			}
		}
		return list;
	}

	public bool GetPlanetLevelUnlock(int planetId)
	{
		if (GetPlanetActivityId(planetId) == 0)
		{
			return true;
		}
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return false;
		}
		if (!activityData.PlanetOpenTime.TryGetValue(planetId, out var value))
		{
			return true;
		}
		if (value == 0L)
		{
			return true;
		}
		return TimeUtil.Instance.GetServerTime() >= (double)value;
	}

	public bool GetSubLevelIsUnlock(int subLevelId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Invalid comparison between Unknown and I4
		Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(subLevelId);
		if (!rhythmShipSubLevelById.HasValue)
		{
			return false;
		}
		RhythmSubLevel value = rhythmShipSubLevelById.Value;
		Dictionary<int, int> dictionary = value.PreLevel();
		if (dictionary == null || dictionary.Count <= 0)
		{
			return true;
		}
		foreach (KeyValuePair<int, int> item in dictionary)
		{
			int key = item.Key;
			int value2 = item.Value;
			Dictionary<int, RhythmSubLevelPb>? subLevelInfoMapBySubLevelId = GetSubLevelInfoMapBySubLevelId(key);
			RhythmSubLevelPb value3 = null;
			subLevelInfoMapBySubLevelId?.TryGetValue(key, out value3);
			RhythmShipRank val = (RhythmShipRank)((value3 != null) ? ((int)value3.BestRank) : 0);
			if ((int)val != 0 && (int)val <= value2)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetSubLevelHasRank(int subLevelId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return false;
		}
		if (!activityData.SubLevelInfoMap.TryGetValue(subLevelId, out RhythmSubLevelPb value))
		{
			return false;
		}
		return (int)value.BestRank > 0;
	}

	public bool GetLevelIsUnlock(int levelId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(levelId);
		if (!rhythmShipLevelById.HasValue)
		{
			return false;
		}
		RhythmShipLevel value = rhythmShipLevelById.Value;
		if (!GetPlanetLevelUnlock(value.Planet))
		{
			return false;
		}
		if (!LevelSubLevelInfoMap.TryGetValue(levelId, out List<int> value2))
		{
			return false;
		}
		if (value2 == null || value2.Count <= 0)
		{
			return false;
		}
		foreach (int item in value2)
		{
			if (GetSubLevelIsUnlock(item))
			{
				return true;
			}
		}
		return false;
	}

	public List<IRhythmShipSubLevelRatingData> GetSubLevelRatingInfo(int levelId)
	{
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return new List<IRhythmShipSubLevelRatingData>();
		}
		List<IRhythmShipSubLevelRatingData> list = new List<IRhythmShipSubLevelRatingData>();
		foreach (RhythmPlayerRankingInfo item3 in activityData.FriendLevelRatingInfoList ?? new List<RhythmPlayerRankingInfo>())
		{
			foreach (RhythmPlayerRankingSubLevelInfo item4 in item3.SubLevelInfo)
			{
				if (item4.SubLevelId == levelId)
				{
					RhythmShipSubLevelRatingData item = new RhythmShipSubLevelRatingData
					{
						PlayerId = item3.PlayerId,
						NameText = item3.Name,
						RoleId = item4.RhythmRoleId,
						Score = item4.Score,
						Accuracy = item4.Accuracy
					};
					list.Add(item);
					break;
				}
			}
		}
		foreach (RhythmPlayerRankingSubLevelInfo item5 in activityData.SelfLevelRatingInfoList ?? new List<RhythmPlayerRankingSubLevelInfo>())
		{
			if (item5.SubLevelId == levelId)
			{
				RhythmShipSubLevelRatingData item2 = new RhythmShipSubLevelRatingData
				{
					PlayerId = PlayerInfoModel.Instance.GetId().GetValueOrDefault(),
					NameText = (PlayerInfoModel.Instance.GetPlayerName() ?? ""),
					RoleId = item5.RhythmRoleId,
					Score = item5.Score,
					Accuracy = item5.Accuracy
				};
				list.Add(item2);
				break;
			}
		}
		list.Sort((IRhythmShipSubLevelRatingData a, IRhythmShipSubLevelRatingData b) => b.Score - a.Score);
		for (int num = 0; num < list.Count; num++)
		{
			list[num].RankingNumber = num + 1;
		}
		return list;
	}

	public IRhythmShipSubLevelRatingData? GetSubLevelSelfRatingInfo(int levelId)
	{
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return null;
		}
		IRhythmShipSubLevelRatingData result = null;
		foreach (RhythmPlayerRankingSubLevelInfo item in activityData.SelfLevelRatingInfoList ?? new List<RhythmPlayerRankingSubLevelInfo>())
		{
			if (item.SubLevelId == levelId)
			{
				result = new RhythmShipSubLevelRatingData
				{
					PlayerId = PlayerInfoModel.Instance.GetId().GetValueOrDefault(),
					NameText = (PlayerInfoModel.Instance.GetPlayerName() ?? ""),
					RoleId = item.RhythmRoleId,
					Score = item.Score,
					Accuracy = item.Accuracy
				};
				break;
			}
		}
		return result;
	}

	public string GetTaskProgressString(int type)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Invalid comparison between Unknown and I4
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return "";
		}
		int num = 0;
		int num2 = 0;
		foreach (KeyValuePair<int, ConditionTask> item in (type == 0) ? activityData.TaskInfoMap : activityData.LimitTaskInfoMap)
		{
			if ((int)item.Value.Status == 2)
			{
				num++;
			}
			num2++;
		}
		return num + "/" + num2;
	}

	public bool GetCanTaskGetReward(int type)
	{
		return ActivityData?.GetCanTaskGetReward(type) ?? false;
	}

	public bool GetCanTaskTabGetReward(int tabIndex, int type)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Invalid comparison between Unknown and I4
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return false;
		}
		List<int> rhythmShipTaskTabByTabIdAndActivityId = RhythmShipConfig.Instance.GetRhythmShipTaskTabByTabIdAndActivityId(tabIndex, activityData.Id);
		Dictionary<int, ConditionTask> dictionary = ((type == 0) ? activityData.TaskInfoMap : activityData.LimitTaskInfoMap);
		foreach (int item in rhythmShipTaskTabByTabIdAndActivityId)
		{
			if (dictionary.TryGetValue(item, out var value) && value != null && (int)value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetLevelRedDotActive(int levelId)
	{
		if (GetLevelActivityId(levelId) == 0)
		{
			return false;
		}
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return false;
		}
		if (!GetLevelIsUnlock(levelId))
		{
			return false;
		}
		LevelSubLevelInfoMap.TryGetValue(levelId, out List<int> value);
		foreach (int item in value ?? new List<int>())
		{
			if (GetSubLevelIsUnlock(item))
			{
				RhythmRedDotPb? redDotInfo = activityData.RedDotInfo;
				if (redDotInfo == null || !redDotInfo.ReadSubLevel.Contains(item))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool GetSubLevelRedDotActive(int subLevelId)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (GetSubLevelActivityId(subLevelId) == 0)
		{
			return false;
		}
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return false;
		}
		RhythmRedDotPb? redDotInfo = activityData.RedDotInfo;
		if (redDotInfo != null && redDotInfo.ReadSubLevel.Contains(subLevelId))
		{
			return false;
		}
		if (!GetSubLevelIsUnlock(subLevelId))
		{
			return false;
		}
		Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(subLevelId);
		if (!rhythmShipSubLevelById.HasValue)
		{
			return false;
		}
		RhythmShipConfig instance = RhythmShipConfig.Instance;
		RhythmSubLevel value = rhythmShipSubLevelById.Value;
		Nullable rhythmShipLevelById = instance.GetRhythmShipLevelById(value.LevelId);
		if (!rhythmShipLevelById.HasValue)
		{
			return false;
		}
		RhythmShipLevel value2 = rhythmShipLevelById.Value;
		if (!GetPlanetLevelUnlock(value2.Planet))
		{
			return false;
		}
		return true;
	}

	public bool GetPlanetRedDotActive(int planet)
	{
		if (GetPlanetActivityId(planet) == 0)
		{
			return false;
		}
		if (ActivityData == null)
		{
			return false;
		}
		if (!GetPlanetLevelUnlock(planet))
		{
			return false;
		}
		foreach (int item in RhythmShipConfig.Instance.GetRhythmShipLevelIdListByPlanet(planet))
		{
			if (GetLevelRedDotActive(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetRoleRedDotActive(int role)
	{
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return false;
		}
		RhythmRedDotPb? redDotInfo = activityData.RedDotInfo;
		if (redDotInfo != null && redDotInfo.ReadRole.Contains(role))
		{
			return false;
		}
		if (!activityData.RoleUnlockList.Contains(role))
		{
			return false;
		}
		return true;
	}

	public bool GetAnyRoleRedDotActive()
	{
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return false;
		}
		foreach (int roleUnlock in activityData.RoleUnlockList)
		{
			RhythmRedDotPb? redDotInfo = activityData.RedDotInfo;
			if (redDotInfo == null || !redDotInfo.ReadRole.Contains(roleUnlock))
			{
				return true;
			}
		}
		return false;
	}

	public string GetCurrentPauseTime()
	{
		float num = RhythmGameController.Instance.CurrentPlayedTime();
		int num2 = (int)Math.Floor((double)num / TimeUtil.Instance.Minute);
		string text = num2.ToString();
		if (num2 < 10)
		{
			text = "0" + text;
		}
		int num3 = (int)Math.Floor((double)num % TimeUtil.Instance.Minute);
		string text2 = num3.ToString();
		if (num3 < 10)
		{
			text2 = "0" + text2;
		}
		return text + ":" + text2;
	}

	public string? GetLevelLockTips(int levelId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		LevelSubLevelInfoMap.TryGetValue(levelId, out List<int> value);
		if (value == null || value.Count <= 0)
		{
			return null;
		}
		Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(value[0]);
		if (!rhythmShipSubLevelById.HasValue)
		{
			return null;
		}
		RhythmSubLevel valueOrDefault = rhythmShipSubLevelById.GetValueOrDefault();
		return valueOrDefault.LockTips;
	}

	public string? GetPlanetOpenLeftTimeString(int planet)
	{
		RhythmShipData activityData = ActivityData;
		if (activityData == null)
		{
			return null;
		}
		if (!activityData.PlanetOpenTime.TryGetValue(planet, out var value))
		{
			return null;
		}
		if (value == 0L)
		{
			return null;
		}
		double remainTime = (double)value - TimeUtil.Instance.GetServerTime();
		string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat(remainTime).CountDownText;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("RhythmShipPlanet_LockTips", (string)null);
		if (localTextNew == null || countDownText == null)
		{
			return null;
		}
		return StringUtils.Format(localTextNew, new string[1] { countDownText });
	}

	public bool GetLevelPreQuestFinish(int levelId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		foreach (int levelPreQuestId in GetLevelPreQuestIdList(levelId))
		{
			if ((int)QuestNewModel.Instance.GetQuestState(levelPreQuestId) < 3)
			{
				return false;
			}
		}
		return true;
	}

	public int GetLevelUnFinishPreQuestId(int levelId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		foreach (int levelPreQuestId in GetLevelPreQuestIdList(levelId))
		{
			if ((int)QuestNewModel.Instance.GetQuestState(levelPreQuestId) < 3)
			{
				return levelPreQuestId;
			}
		}
		return 0;
	}

	public List<int> GetLevelPreQuestIdList(int levelId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(levelId);
		object obj;
		if (!rhythmShipLevelById.HasValue)
		{
			obj = null;
		}
		else
		{
			RhythmShipLevel valueOrDefault = rhythmShipLevelById.GetValueOrDefault();
			obj = valueOrDefault.PreQuestArray();
		}
		int[] array = (int[])obj;
		if (array == null)
		{
			return new List<int>();
		}
		return new List<int>(array);
	}

	public bool GetIsInRhythmShipLevel()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		int instanceId = CreatureModel.Instance.GetInstanceId();
		Nullable config = InstanceDungeonConfig.Instance.GetConfig(instanceId);
		if (config.HasValue)
		{
			InstanceDungeon value = config.Value;
			if (value.InstSubType == 53)
			{
				return true;
			}
		}
		return false;
	}

	public void TrackLevelPreQuest(int levelId)
	{
		int levelUnFinishPreQuestId = GetLevelUnFinishPreQuestId(levelId);
		if (levelUnFinishPreQuestId != 0 && levelUnFinishPreQuestId != QuestNewModel.Instance.GetCurTrackedQuest()?.Id)
		{
			QuestNewController.Instance.RequestTrackQuest(levelUnFinishPreQuestId, bTrack: true, ERequestTrackOperate.Manual);
		}
	}

	public int GetSubLevelActivityId(int subLevelId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipSubLevelById = RhythmShipConfig.Instance.GetRhythmShipSubLevelById(subLevelId);
		if (!rhythmShipSubLevelById.HasValue)
		{
			return 0;
		}
		RhythmSubLevel value = rhythmShipSubLevelById.Value;
		return GetLevelActivityId(value.LevelId);
	}

	public int GetLevelActivityId(int levelId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(levelId);
		if (!rhythmShipLevelById.HasValue)
		{
			return 0;
		}
		RhythmShipLevel value = rhythmShipLevelById.Value;
		return GetPlanetActivityId(value.Planet);
	}

	public int GetPlanetActivityId(int planet)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable rhythmShipPlanetById = RhythmShipConfig.Instance.GetRhythmShipPlanetById(planet);
		if (!rhythmShipPlanetById.HasValue)
		{
			return 0;
		}
		RhythmShipPlanet valueOrDefault = rhythmShipPlanetById.GetValueOrDefault();
		return valueOrDefault.ActivityId;
	}

	public Dictionary<int, RhythmSubLevelPb>? GetSubLevelInfoMapBySubLevelId(int subLevelId)
	{
		if (Instance.GetSubLevelActivityId(subLevelId) == 0)
		{
			return Instance.MainLineSubLevelInfoMap;
		}
		return Instance.ActivityData?.SubLevelInfoMap;
	}

	public Dictionary<int, RhythmSubLevelPb>? GetSubLevelInfoMapByLevelId(int levelId)
	{
		if (Instance.GetLevelActivityId(levelId) == 0)
		{
			return Instance.MainLineSubLevelInfoMap;
		}
		return Instance.ActivityData?.SubLevelInfoMap;
	}

	public void SetLocalCalibrationValue(int value)
	{
		LocalCalibrationValue = value;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RhythmShipLocalCalibrationValue, value);
	}

	public bool GetLocalHavePlayAniByLevelId(int levelId)
	{
		return LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RhythmShipHavePlayAniLevelId)?.Contains(levelId) ?? false;
	}

	public void SetLocalHavePlayAniLevelId(int levelId)
	{
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RhythmShipHavePlayAniLevelId) ?? new HashSet<int>();
		hashSet.Add(levelId);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RhythmShipHavePlayAniLevelId, hashSet);
	}

	public bool GetCurrentLevelIsMainLine()
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (RhythmShipLevelId == 0)
		{
			return false;
		}
		Nullable rhythmShipLevelById = RhythmShipConfig.Instance.GetRhythmShipLevelById(RhythmShipLevelId);
		if (!rhythmShipLevelById.HasValue)
		{
			return false;
		}
		RhythmShipConfig instance = RhythmShipConfig.Instance;
		RhythmShipLevel value = rhythmShipLevelById.Value;
		Nullable rhythmShipPlanetById = instance.GetRhythmShipPlanetById(value.Planet);
		if (!rhythmShipPlanetById.HasValue)
		{
			return false;
		}
		RhythmShipPlanet value2 = rhythmShipPlanetById.Value;
		return value2.ActivityId <= 0;
	}

	public List<int> SortTaskItem(List<int> taskList, bool isLimit = false)
	{
		Dictionary<int, ConditionTask> taskInfoMap = (isLimit ? Instance.ActivityData.LimitTaskInfoMap : Instance.ActivityData.TaskInfoMap);
		taskList.Sort((int a, int b) =>
		{
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0023: Unknown result type (might be due to invalid IL or missing references)
			//IL_0024: Unknown result type (might be due to invalid IL or missing references)
			//IL_0026: Invalid comparison between Unknown and I4
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_002e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0030: Invalid comparison between Unknown and I4
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0034: Unknown result type (might be due to invalid IL or missing references)
			ConditionTaskState status = taskInfoMap[a].Status;
			ConditionTaskState status2 = taskInfoMap[b].Status;
			int num = (((int)status != 1) ? (status + 1) : 0);
			int num2 = (((int)status2 != 1) ? (status2 + 1) : 0);
			return num - num2;
		});
		return taskList;
	}

	public static RhythmShipModel GetOrCreateInstance()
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
		_Instance = new RhythmShipModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RhythmShipModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
