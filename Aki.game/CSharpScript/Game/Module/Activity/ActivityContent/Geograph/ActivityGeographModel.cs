using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map;
using UnrealEngine;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Geograph;

[Model(0)]
public class ActivityGeographModel : ModelBase
{
	private ActivityGeographData? _activityData;

	private readonly Dictionary<int, GeographLevel> _levelMap = new Dictionary<int, GeographLevel>();

	private readonly Dictionary<int, int> _hintCircleConfirmedIndex = new Dictionary<int, int>();

	private readonly HashSet<int> _photoTakenLevelIds = new HashSet<int>();

	private static ActivityGeographModel? _Instance;

	public int ActivityId { get; private set; }

	public int CurrentSelectLevelId { get; private set; }

	public int PendingPhotoLevelId { get; private set; }

	public bool IsAwaitingPhotoResult { get; set; }

	public UTexture2D? LastPhotoTexture { get; private set; }

	public int PhotoSessionId { get; private set; }

	public bool IsGeographMapOpen { get; set; }

	public bool IsShowingMapMarks { get; set; }

	public static ActivityGeographModel Instance => _Instance;

	public void SetActivityData(ActivityGeographData activityData)
	{
		_activityData = activityData;
		ActivityId = activityData.Id;
	}

	public ActivityGeographData? GetActivityData()
	{
		return _activityData;
	}

	public void ResetLevels(IEnumerable<GeographLevelInfo>? infos)
	{
		_levelMap.Clear();
		if (infos == null)
		{
			return;
		}
		foreach (GeographLevelInfo info in infos)
		{
			UpdateLevel(info);
		}
	}

	public bool UpdateLevel(GeographLevelInfo info)
	{
		bool num = _levelMap.TryGetValue(info.Id, out GeographLevel value) && value.PhotoCompleted;
		if (!_levelMap.TryGetValue(info.Id, out GeographLevel value2))
		{
			value2 = new GeographLevel();
			_levelMap[info.Id] = value2;
		}
		value2.Id = info.Id;
		value2.UnlockTime = info.UnlockTime;
		value2.GuessCount = info.GuessCount;
		value2.BestScore = info.BestScore;
		value2.UsedHintBits = info.UsedHintBits;
		value2.PhotoCompleted = info.PhotoCompleted;
		value2.Rewarded = info.Rewarded;
		value2.UnlockedHintCount = info.UnlockedHintCount;
		value2.PhotoTime = info.PhotoTime;
		value2.RecentGuesses = new List<GeographPoint>((IEnumerable<GeographPoint>)info.RecentGuesses);
		value2.Answer = info.Answer;
		value2.MapLocation = info.MapLocation;
		value2.UsedHints = new List<GeographHint>((IEnumerable<GeographHint>)info.UsedHints);
		if (!num)
		{
			return value2.PhotoCompleted;
		}
		return false;
	}

	public void SetPendingPhotoLevelId(int levelId)
	{
		PendingPhotoLevelId = levelId;
	}

	public int GetActivePhotoLevelId()
	{
		if (PendingPhotoLevelId == 0)
		{
			return 0;
		}
		GeographAnswer answer = GetAnswer(PendingPhotoLevelId);
		if (answer == null || answer.MapMarkId == 0)
		{
			return 0;
		}
		if (!TrackModel.Instance.IsTracking(ETrackSource.MapMark, answer.MapMarkId))
		{
			return 0;
		}
		return PendingPhotoLevelId;
	}

	public int BeginPhotoSession()
	{
		PhotoSessionId++;
		LastPhotoTexture = null;
		IsAwaitingPhotoResult = false;
		return PhotoSessionId;
	}

	public bool SetPhotoTexture(int sessionId, UTexture2D texture)
	{
		if (sessionId != PhotoSessionId)
		{
			return false;
		}
		LastPhotoTexture = texture;
		return true;
	}

	public void ReleasePhotoSession(int sessionId)
	{
		if (sessionId == PhotoSessionId)
		{
			BeginPhotoSession();
		}
	}

	public int GetNextLevelId(int levelId)
	{
		EGeographDifficulty difficulty = ActivityGeographConfig.Instance.GetDifficulty(levelId);
		List<int> levelIdsByDifficulty = GetLevelIdsByDifficulty(difficulty);
		int num = levelIdsByDifficulty.IndexOf(levelId);
		if (num < 0 || num + 1 >= levelIdsByDifficulty.Count)
		{
			return 0;
		}
		int num2 = levelIdsByDifficulty[num + 1];
		if (!IsLevelPlayable(num2))
		{
			return 0;
		}
		return num2;
	}

	public GeographLevel? GetLevel(int levelId)
	{
		_levelMap.TryGetValue(levelId, out GeographLevel value);
		return value;
	}

	public bool IsLevelTimeUnlocked(int levelId)
	{
		GeographLevel level = GetLevel(levelId);
		if (level == null || level.UnlockTime <= 0)
		{
			return false;
		}
		return TimeUtil.Instance.GetServerTime() >= (double)level.UnlockTime;
	}

	public bool IsHardLevelPreConditionMet(int levelId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = ActivityGeographConfig.Instance.GetLevelConfig(levelId);
		if (levelConfig.HasValue)
		{
			GeographLevel value = levelConfig.Value;
			if (value.Difficulty == 1)
			{
				ActivityGeographConfig instance = ActivityGeographConfig.Instance;
				value = levelConfig.Value;
				int activityId = value.ActivityId;
				value = levelConfig.Value;
				int levelIdByChapter = instance.GetLevelIdByChapter(activityId, value.Chapter, EGeographDifficulty.Normal);
				if (levelIdByChapter != 0)
				{
					return IsPhotoCompleted(levelIdByChapter);
				}
				return false;
			}
		}
		return true;
	}

	public bool IsNormalLevelPreConditionMet(int levelId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = ActivityGeographConfig.Instance.GetLevelConfig(levelId);
		if (levelConfig.HasValue)
		{
			GeographLevel value = levelConfig.Value;
			if (value.Difficulty == 0)
			{
				int prevNormalLevelId = GetPrevNormalLevelId(levelId);
				if (prevNormalLevelId != 0)
				{
					return IsPhotoCompleted(prevNormalLevelId);
				}
				return true;
			}
		}
		return true;
	}

	public int GetPrevNormalLevelId(int levelId)
	{
		List<int> levelIdsByDifficulty = GetLevelIdsByDifficulty(EGeographDifficulty.Normal);
		int num = levelIdsByDifficulty.IndexOf(levelId);
		if (num <= 0)
		{
			return 0;
		}
		return levelIdsByDifficulty[num - 1];
	}

	public bool IsLevelPlayable(int levelId)
	{
		if (IsLevelTimeUnlocked(levelId) && IsNormalLevelPreConditionMet(levelId))
		{
			return IsHardLevelPreConditionMet(levelId);
		}
		return false;
	}

	public bool IsGuessCompleted(int levelId)
	{
		return GetLevel(levelId)?.IsGuessCompleted ?? false;
	}

	public int GetHintCircleConfirmedIndex(int levelId)
	{
		if (!_hintCircleConfirmedIndex.TryGetValue(levelId, out var value))
		{
			return -1;
		}
		return value;
	}

	public void SetHintCircleConfirmedIndex(int levelId, int index)
	{
		if (index >= 0 && (!_hintCircleConfirmedIndex.TryGetValue(levelId, out var value) || index > value))
		{
			_hintCircleConfirmedIndex[levelId] = index;
		}
	}

	public GeographPoint? GetLastGuess(int levelId)
	{
		return GetLevel(levelId)?.LastGuess;
	}

	public GeographAnswer? GetAnswer(int levelId)
	{
		return GetLevel(levelId)?.Answer;
	}

	public int GetLevelIdByPhotoRangeEntity(int entityId)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		if (entityId <= 0)
		{
			return 0;
		}
		int num = 0;
		foreach (var (num3, geographLevel2) in _levelMap)
		{
			GeographAnswer answer = geographLevel2.Answer;
			if (answer == null || answer.MapMarkId <= 0)
			{
				continue;
			}
			Nullable configMark = MapConfig.Instance.GetConfigMark(answer.MapMarkId);
			if (!configMark.HasValue)
			{
				continue;
			}
			MapMark valueOrDefault = configMark.GetValueOrDefault();
			if (valueOrDefault.EntityConfigId == entityId)
			{
				if (num != 0)
				{
					return 0;
				}
				num = num3;
			}
		}
		return num;
	}

	public int GetLevelIdByAnswerMarkId(int markId)
	{
		foreach (var (result, geographLevel2) in _levelMap)
		{
			GeographAnswer? answer = geographLevel2.Answer;
			if (answer != null && answer.MapMarkId == markId)
			{
				return result;
			}
		}
		return 0;
	}

	public bool IsPhotoCompleted(int levelId)
	{
		return GetLevel(levelId)?.PhotoCompleted ?? false;
	}

	public void MarkPhotoTaken(int levelId)
	{
		if (levelId > 0)
		{
			_photoTakenLevelIds.Add(levelId);
		}
	}

	public bool IsPhotoTaken(int levelId)
	{
		return _photoTakenLevelIds.Contains(levelId);
	}

	public bool IsRewarded(int levelId)
	{
		return GetLevel(levelId)?.Rewarded ?? false;
	}

	public void MarkLevelRewarded(int levelId)
	{
		GeographLevel level = GetLevel(levelId);
		if (level != null)
		{
			level.Rewarded = true;
		}
	}

	public EGeographLevelState GetLevelState(int levelId)
	{
		GeographLevel level = GetLevel(levelId);
		if (level == null || !IsLevelPlayable(levelId))
		{
			return EGeographLevelState.Locked;
		}
		if (level.Rewarded)
		{
			return EGeographLevelState.Rewarded;
		}
		if (level.PhotoCompleted)
		{
			return EGeographLevelState.PhotoCompleted;
		}
		if (level.IsGuessCompleted)
		{
			return EGeographLevelState.GuessCompleted;
		}
		if (!HasExploredLevel(levelId))
		{
			return EGeographLevelState.Unlock;
		}
		return EGeographLevelState.Guessing;
	}

	public EGeographRewardState GetRewardState(int levelId)
	{
		GeographLevel level = GetLevel(levelId);
		if (level == null || !level.PhotoCompleted)
		{
			return EGeographRewardState.InProgress;
		}
		if (!level.Rewarded)
		{
			return EGeographRewardState.CanReceive;
		}
		return EGeographRewardState.Received;
	}

	public bool IsHintUnlocked(int levelId, int stage)
	{
		GeographLevel level = GetLevel(levelId);
		if (level != null && stage >= 1)
		{
			return stage <= level.UnlockedHintCount;
		}
		return false;
	}

	public bool IsHintUsed(int levelId, int stage)
	{
		return GetLevel(levelId)?.IsHintUsed(stage) ?? false;
	}

	public GeographHint? GetUsedHint(int levelId, int stage)
	{
		return GetLevel(levelId)?.GetUsedHint(stage);
	}

	public IReadOnlyDictionary<int, GeographLevel> GetAllLevels()
	{
		return _levelMap;
	}

	public List<int> GetLevelIdsByDifficulty(EGeographDifficulty difficulty)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (GeographLevel item in ActivityGeographConfig.Instance.GetLevelConfigsByActivity(ActivityId))
		{
			GeographLevel current = item;
			if (current.Difficulty == (int)difficulty)
			{
				list.Add(current.Id);
			}
		}
		list.Sort((int a, int b) =>
		{
			//IL_0026: Unknown result type (might be due to invalid IL or missing references)
			//IL_002b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_0049: Unknown result type (might be due to invalid IL or missing references)
			Nullable levelConfig = ActivityGeographConfig.Instance.GetLevelConfig(a);
			Nullable levelConfig2 = ActivityGeographConfig.Instance.GetLevelConfig(b);
			int num;
			GeographLevel valueOrDefault;
			if (!levelConfig.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault = levelConfig.GetValueOrDefault();
				num = valueOrDefault.Chapter;
			}
			int num2 = num;
			int value;
			if (!levelConfig2.HasValue)
			{
				value = 0;
			}
			else
			{
				valueOrDefault = levelConfig2.GetValueOrDefault();
				value = valueOrDefault.Chapter;
			}
			return num2.CompareTo(value);
		});
		return list;
	}

	public (int Completed, int Total) GetProgress()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		foreach (GeographLevel item in ActivityGeographConfig.Instance.GetLevelConfigsByActivity(ActivityId))
		{
			GeographLevel current = item;
			num++;
			if (IsPhotoCompleted(current.Id))
			{
				num2++;
			}
		}
		return (Completed: num2, Total: num);
	}

	public bool IsAllLevelRewarded()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		List<GeographLevel> levelConfigsByActivity = ActivityGeographConfig.Instance.GetLevelConfigsByActivity(ActivityId);
		if (levelConfigsByActivity.Count == 0)
		{
			return false;
		}
		foreach (GeographLevel item in levelConfigsByActivity)
		{
			GeographLevel current = item;
			if (!IsPhotoCompleted(current.Id))
			{
				return false;
			}
			if (current.RewardDrop != 0 && !IsRewarded(current.Id))
			{
				return false;
			}
		}
		return true;
	}

	public bool CanTakeReward(int levelId)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		GeographLevel level = GetLevel(levelId);
		if (level == null || !level.PhotoCompleted || level.Rewarded)
		{
			return false;
		}
		Nullable levelConfig = ActivityGeographConfig.Instance.GetLevelConfig(levelId);
		if (levelConfig.HasValue)
		{
			GeographLevel value = levelConfig.Value;
			return value.RewardDrop != 0;
		}
		return false;
	}

	public List<int> GetRewardableLevelIds()
	{
		List<int> list = new List<int>();
		foreach (int key in _levelMap.Keys)
		{
			if (CanTakeReward(key))
			{
				list.Add(key);
			}
		}
		return list;
	}

	public bool HasRewardRedDot()
	{
		foreach (int key in _levelMap.Keys)
		{
			if (CanTakeReward(key))
			{
				return true;
			}
		}
		return false;
	}

	public int GetHintRemainGuessCount(int levelId, int stage)
	{
		if (IsHintUnlocked(levelId, stage))
		{
			return 0;
		}
		int hintUnlockGuessCount = ActivityGeographConfig.Instance.GetHintUnlockGuessCount(levelId, stage);
		if (hintUnlockGuessCount < 0)
		{
			return 0;
		}
		int num = hintUnlockGuessCount - (GetLevel(levelId)?.GuessCount ?? 0);
		if (num <= 0)
		{
			return 0;
		}
		return num;
	}

	public bool HasExploredLevel(int levelId)
	{
		int cacheKey = ActivityGeographDefine.GetCacheKey(levelId, EGeographCacheSlot.Explored);
		return ActivityModel.Instance.GetActivityCacheDataByKey(ActivityId, 0, cacheKey) != 0;
	}

	public void MarkLevelExplored(int levelId)
	{
		int cacheKey = ActivityGeographDefine.GetCacheKey(levelId, EGeographCacheSlot.Explored);
		ActivityModel.Instance.SaveActivityDataByKey(ActivityId, cacheKey, 1);
	}

	public void SetCurrentSelectLevelId(int levelId)
	{
		CurrentSelectLevelId = levelId;
	}

	public EGeographDisplayState GetDisplayState(int levelId)
	{
		if (!IsLevelPlayable(levelId))
		{
			return EGeographDisplayState.Locked;
		}
		if (IsPhotoCompleted(levelId))
		{
			return EGeographDisplayState.Completed;
		}
		if (!HasExploredLevel(levelId))
		{
			return EGeographDisplayState.Unexplored;
		}
		return EGeographDisplayState.Exploring;
	}

	public ActivityGeographDefine.GeographLevelSnapshot GetLevelSnapshot(int levelId)
	{
		GeographLevel level = GetLevel(levelId);
		return new ActivityGeographDefine.GeographLevelSnapshot(levelId, ActivityGeographConfig.Instance.GetChapter(levelId), ActivityGeographConfig.Instance.GetDifficulty(levelId), GetLevelState(levelId), GetRewardState(levelId), HasExploredLevel(levelId), CanTakeReward(levelId), HasLevelUnlockRedDot(levelId), level?.BestScore ?? 0, level?.GuessCount ?? 0);
	}

	public List<ActivityGeographDefine.GeographLevelSnapshot> GetLevelSnapshots(EGeographDifficulty difficulty)
	{
		List<ActivityGeographDefine.GeographLevelSnapshot> list = new List<ActivityGeographDefine.GeographLevelSnapshot>();
		foreach (int item in GetLevelIdsByDifficulty(difficulty))
		{
			list.Add(GetLevelSnapshot(item));
		}
		return list;
	}

	public (int Completed, int Total) GetProgressByDifficulty(EGeographDifficulty difficulty)
	{
		int num = 0;
		int num2 = 0;
		foreach (int item in GetLevelIdsByDifficulty(difficulty))
		{
			num++;
			if (IsPhotoCompleted(item))
			{
				num2++;
			}
		}
		return (Completed: num2, Total: num);
	}

	public int GetDefaultSelectLevelId(EGeographDifficulty difficulty)
	{
		List<int> levelIdsByDifficulty = GetLevelIdsByDifficulty(difficulty);
		if (levelIdsByDifficulty.Count == 0)
		{
			return 0;
		}
		int num = 0;
		foreach (int item in levelIdsByDifficulty)
		{
			if (IsLevelPlayable(item))
			{
				if (!IsPhotoCompleted(item))
				{
					return item;
				}
				num = item;
			}
		}
		if (num == 0)
		{
			return levelIdsByDifficulty[0];
		}
		return num;
	}

	public bool HasLevelUnlockRedDot(int levelId)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		if (!IsLevelPlayable(levelId) || IsLevelUnlockRead(levelId))
		{
			return false;
		}
		Nullable levelConfig = ActivityGeographConfig.Instance.GetLevelConfig(levelId);
		if (levelConfig.HasValue)
		{
			GeographLevel value = levelConfig.Value;
			if (value.Difficulty != 1)
			{
				value = levelConfig.Value;
				return value.UnLockDay > 0;
			}
			return true;
		}
		return false;
	}

	public bool HasRedDotByDifficulty(EGeographDifficulty difficulty)
	{
		foreach (int item in GetLevelIdsByDifficulty(difficulty))
		{
			if (HasLevelUnlockRedDot(item) || CanTakeReward(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasFirstUnlockRedDot()
	{
		if (ActivityId == 0 || _activityData == null || !_activityData.IsUnLock() || ActivityModel.Instance.GetActivityById(ActivityId) == null)
		{
			return false;
		}
		if (ActivityModel.Instance.GetActivityCacheDataByKey(ActivityId, 0, 1) != 0)
		{
			return false;
		}
		foreach (GeographLevel value in _levelMap.Values)
		{
			if (value.GuessCount > 0 || value.PhotoCompleted || value.Rewarded || HasExploredLevel(value.Id))
			{
				return false;
			}
		}
		return true;
	}

	public bool MarkFirstUnlockRead()
	{
		if (!HasFirstUnlockRedDot())
		{
			return false;
		}
		ActivityModel.Instance.SaveActivityDataByKey(ActivityId, 1, 1);
		return true;
	}

	public bool HasAnyRedDot()
	{
		if (!HasFirstUnlockRedDot() && !HasRedDotByDifficulty(EGeographDifficulty.Normal))
		{
			return HasRedDotByDifficulty(EGeographDifficulty.Hard);
		}
		return true;
	}

	private bool IsLevelUnlockRead(int levelId)
	{
		int cacheKey = ActivityGeographDefine.GetCacheKey(levelId, EGeographCacheSlot.UnlockRead);
		return ActivityModel.Instance.GetActivityCacheDataByKey(ActivityId, 0, cacheKey) != 0;
	}

	public bool MarkLevelViewed(int levelId)
	{
		if (!HasLevelUnlockRedDot(levelId))
		{
			return false;
		}
		int cacheKey = ActivityGeographDefine.GetCacheKey(levelId, EGeographCacheSlot.UnlockRead);
		ActivityModel.Instance.SaveActivityDataByKey(ActivityId, cacheKey, 1);
		return true;
	}

	public bool IsHintOpened(int levelId, int stage)
	{
		if (stage < 1 || stage > 31 || !IsHintUsed(levelId, stage))
		{
			return false;
		}
		int cacheKey = ActivityGeographDefine.GetCacheKey(levelId, EGeographCacheSlot.HintOpened);
		return (ActivityModel.Instance.GetActivityCacheDataByKey(ActivityId, 0, cacheKey) & (1 << stage - 1)) != 0;
	}

	public void SetHintOpened(int levelId, int stage, bool opened)
	{
		if (stage >= 1 && stage <= 31)
		{
			int cacheKey = ActivityGeographDefine.GetCacheKey(levelId, EGeographCacheSlot.HintOpened);
			int activityCacheDataByKey = ActivityModel.Instance.GetActivityCacheDataByKey(ActivityId, 0, cacheKey);
			int num = 1 << stage - 1;
			int num2 = (opened ? (activityCacheDataByKey | num) : (activityCacheDataByKey & ~num));
			if (num2 != activityCacheDataByKey)
			{
				ActivityModel.Instance.SaveActivityDataByKey(ActivityId, cacheKey, num2);
			}
		}
	}

	protected override bool OnClear()
	{
		_levelMap.Clear();
		_hintCircleConfirmedIndex.Clear();
		_photoTakenLevelIds.Clear();
		_activityData = null;
		PendingPhotoLevelId = 0;
		BeginPhotoSession();
		IsGeographMapOpen = false;
		IsShowingMapMarks = false;
		ActivityId = 0;
		CurrentSelectLevelId = 0;
		return ((ModelBase)this).OnClear();
	}

	public static ActivityGeographModel GetOrCreateInstance()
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
		_Instance = new ActivityGeographModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityGeographModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
