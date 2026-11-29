using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.BossPiling;

public class BossPilingActivityData : ActivityBaseData
{
	protected Dictionary<int, BossPilingTaskInfo> TaskMap = new Dictionary<int, BossPilingTaskInfo>();

	protected Dictionary<int, HashSet<BossPilingTaskInfo>> TaskLevelGroup = new Dictionary<int, HashSet<BossPilingTaskInfo>>();

	protected Dictionary<int, BossPilingLevelInfo> LevelMap = new Dictionary<int, BossPilingLevelInfo>();

	protected int CurLevelId;

	protected Dictionary<int, int> CurBuffMap = new Dictionary<int, int>();

	public override bool RedPointShowState
	{
		get
		{
			if (!CheckIfInShowTime())
			{
				return false;
			}
			if (GetIfFirstOpen())
			{
				return true;
			}
			if (!CheckTaskRedDot())
			{
				return CheckLevelRedDot();
			}
			return true;
		}
	}

	protected override void OnInit(ActivityData data)
	{
		BossPilingActivityInfo bossPilingActivityInfo = data.BossPilingActivityInfo;
		if (bossPilingActivityInfo != null)
		{
			UpdateTaskData((IReadOnlyList<ConditionTask>)bossPilingActivityInfo.ConditionTasks);
			UpdateLevelData((IReadOnlyList<BossPilingLevelInfo>)bossPilingActivityInfo.BossPilingLevelInfos);
			if (BossPilingController.Instance.CacheBuffMap != null)
			{
				CurLevelId = BossPilingController.Instance.CacheLevelId;
				BossPilingController.Instance.CacheLevelId = 0;
				CurBuffMap = BossPilingController.Instance.CacheBuffMap;
				BossPilingController.Instance.CacheBuffMap = null;
			}
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		BossPilingActivityInfo bossPilingActivityInfo = data.BossPilingActivityInfo;
		if (bossPilingActivityInfo != null)
		{
			UpdateTaskData((IReadOnlyList<ConditionTask>)bossPilingActivityInfo.ConditionTasks);
			UpdateLevelData((IReadOnlyList<BossPilingLevelInfo>)bossPilingActivityInfo.BossPilingLevelInfos);
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, BossPilingTaskInfo> item in TaskMap)
		{
			item.Deconstruct(out var _, out var value);
			if ((int)value.Status != 2)
			{
				return false;
			}
		}
		return true;
	}

	public void UpdateTaskData(IReadOnlyList<ConditionTask> tasks)
	{
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		foreach (ConditionTask task in tasks)
		{
			if (TaskMap.ContainsKey(task.Id))
			{
				BossPilingTaskInfo bossPilingTaskInfo = TaskMap[task.Id];
				bossPilingTaskInfo.Current = task.Current;
				bossPilingTaskInfo.Target = task.Target;
				bossPilingTaskInfo.Status = task.Status;
				continue;
			}
			BossPilingTaskInfo bossPilingTaskInfo2 = new BossPilingTaskInfo
			{
				Id = task.Id,
				Current = task.Current,
				Target = task.Target,
				Status = task.Status
			};
			TaskMap[task.Id] = bossPilingTaskInfo2;
			BossPilingTask value = BossPilingConfig.Instance.GetTaskInfo(task.Id).Value;
			int belongLevel = value.BelongLevel;
			if (!TaskLevelGroup.ContainsKey(belongLevel))
			{
				TaskLevelGroup[belongLevel] = new HashSet<BossPilingTaskInfo>();
			}
			TaskLevelGroup[belongLevel].Add(bossPilingTaskInfo2);
		}
		EventSystem.Instance.Emit(EEventName.OnBossPilingReward);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public List<BossPilingTaskInfo> GetBaseTaskGroupByLevel(int levelId)
	{
		return new List<BossPilingTaskInfo>(TaskLevelGroup.GetValueOrDefault(levelId) ?? new HashSet<BossPilingTaskInfo>());
	}

	public List<ActivityRewardData> GetTaskGroupByLevel(int levelId)
	{
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0143: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Invalid comparison between Unknown and I4
		List<BossPilingTaskInfo> list = new List<BossPilingTaskInfo>(TaskLevelGroup.GetValueOrDefault(levelId) ?? new HashSet<BossPilingTaskInfo>());
		list.Sort(TaskGroupSort);
		List<ActivityRewardData> list2 = new List<ActivityRewardData>();
		foreach (BossPilingTaskInfo item2 in list)
		{
			BossPilingTask value = BossPilingConfig.Instance.GetTaskInfo(item2.Id).Value;
			List<TItem> dropPackagePreviewItemList = RewardConfig.Instance.GetDropPackagePreviewItemList(value.DropId);
			BossPilingLevelInfo levelInfo = GetLevelInfo(value.BelongLevel);
			ActivityRewardData activityRewardData = new ActivityRewardData();
			activityRewardData.Id = item2.Id;
			activityRewardData.NameText = "";
			activityRewardData.NameTextId = "BossPilingActivity_Reward08";
			activityRewardData.RewardList = dropPackagePreviewItemList.ToArray();
			activityRewardData.NameTextArgs = new string[2]
			{
				Math.Min(value.RewardCount, levelInfo.BossHp).ToString(),
				value.RewardCount.ToString()
			};
			activityRewardData.RewardState = BossPilingDefine.BossPilingTaskStateToRewardStateResolver[item2.Status];
			activityRewardData.RewardButtonTextId = BossPilingDefine.BossPilingTaskStateToRewardText[item2.Status];
			activityRewardData.RewardButtonRedDot = (int)item2.Status == 1;
			activityRewardData.ClickFunction = () =>
			{
				//IL_000b: Unknown result type (might be due to invalid IL or missing references)
				BossPilingController.Instance.RequestBossPilingReward(levelId);
			};
			ActivityRewardData item = activityRewardData;
			list2.Add(item);
		}
		return list2;
	}

	public List<int> GetTaskTabList()
	{
		List<int> list = new List<int>(TaskLevelGroup.Keys);
		list.Sort((int a, int b) => a - b);
		return list;
	}

	private int TaskGroupSort(BossPilingTaskInfo a, BossPilingTaskInfo b)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Invalid comparison between Unknown and I4
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Invalid comparison between Unknown and I4
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Invalid comparison between Unknown and I4
		if (a.Status == b.Status)
		{
			return a.Id - b.Id;
		}
		int num = (((int)a.Status == 2) ? 2 : (((int)a.Status != 1) ? 1 : 0));
		int num2 = (((int)b.Status == 2) ? 2 : (((int)b.Status != 1) ? 1 : 0));
		return num - num2;
	}

	public bool CheckLevelTaskRedDot(int levelId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		HashSet<BossPilingTaskInfo> valueOrDefault = TaskLevelGroup.GetValueOrDefault(levelId);
		if (valueOrDefault == null)
		{
			return false;
		}
		foreach (BossPilingTaskInfo item in valueOrDefault)
		{
			if ((int)item.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetTaskNumState()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		int num = 0;
		foreach (var (_, bossPilingTaskInfo2) in TaskMap)
		{
			num += (((int)bossPilingTaskInfo2.Status == 2) ? 1 : 0);
		}
		return new List<int> { num, TaskMap.Count };
	}

	public bool CheckTaskRedDot()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, BossPilingTaskInfo> item in TaskMap)
		{
			item.Deconstruct(out var _, out var value);
			if ((int)value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateLevelData(IReadOnlyList<BossPilingLevelInfo> levels)
	{
		foreach (BossPilingLevelInfo level in levels)
		{
			if (LevelMap.ContainsKey(level.Id))
			{
				BossPilingLevelInfo bossPilingLevelInfo = LevelMap[level.Id];
				bossPilingLevelInfo.BossHp = level.BossHpNum;
				bossPilingLevelInfo.UnlockTime = GetUnlockTime(level.UnlockTime);
				bossPilingLevelInfo.SelectedRoleIds.Clear();
				bossPilingLevelInfo.SelectedRoleIds.AddRange((IEnumerable<int>)level.SelectRoleIds);
				bossPilingLevelInfo.SelectedTagBranchIds.Clear();
				bossPilingLevelInfo.SelectedTagBranchIds.AddRange((IEnumerable<int>)level.SkillBranchId);
				bossPilingLevelInfo.IsUnlock = CheckTimeIsUnlock(bossPilingLevelInfo.UnlockTime);
			}
			else
			{
				BossPilingLevelInfo value = new BossPilingLevelInfo
				{
					Id = level.Id,
					BossHp = level.BossHpNum,
					UnlockTime = GetUnlockTime(level.UnlockTime),
					SelectedRoleIds = new List<int>((IEnumerable<int>)level.SelectRoleIds),
					SelectedTagBranchIds = new List<int>((IEnumerable<int>)level.SkillBranchId),
					IsUnlock = CheckTimeIsUnlock(GetUnlockTime(level.UnlockTime))
				};
				LevelMap[level.Id] = value;
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public List<BossPilingLevelInfo> GetAllLevelInfo()
	{
		List<BossPilingLevelInfo> list = new List<BossPilingLevelInfo>(LevelMap.Values);
		list.Sort((BossPilingLevelInfo a, BossPilingLevelInfo b) => a.Id - b.Id);
		return list;
	}

	public List<int> GetStarAchievement(int level)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelInfo = BossPilingConfig.Instance.GetLevelInfo(level);
		BossPilingLevelInfo valueOrDefault = LevelMap.GetValueOrDefault(level);
		if (!levelInfo.HasValue || valueOrDefault == null)
		{
			return new List<int> { 0, 0 };
		}
		int num = 0;
		BossPilingLevels value = levelInfo.Value;
		foreach (int item in value.AchievementIter())
		{
			if (item <= valueOrDefault.BossHp)
			{
				num++;
			}
		}
		List<int> list = new List<int> { num };
		value = levelInfo.Value;
		list.Add(value.Achievement().Length);
		return list;
	}

	public void RefreshUnlockState()
	{
		foreach (var (_, bossPilingLevelInfo2) in LevelMap)
		{
			bossPilingLevelInfo2.IsUnlock = CheckTimeIsUnlock(bossPilingLevelInfo2.UnlockTime);
		}
	}

	public int GetFirstSelectLevel()
	{
		int num = 0;
		int key;
		BossPilingLevelInfo value;
		foreach (KeyValuePair<int, BossPilingLevelInfo> item in LevelMap)
		{
			item.Deconstruct(out key, out value);
			int num2 = key;
			if (value.IsUnlock)
			{
				List<int> starAchievement = GetStarAchievement(num2);
				int num3 = starAchievement[0];
				int num4 = starAchievement[1];
				if (num3 < num4 && (num == 0 || num > num2))
				{
					num = num2;
				}
			}
		}
		if (num == 0)
		{
			foreach (KeyValuePair<int, BossPilingLevelInfo> item2 in LevelMap)
			{
				item2.Deconstruct(out key, out value);
				int num5 = key;
				if (value.IsUnlock)
				{
					num = num5;
					break;
				}
			}
		}
		return num;
	}

	public BossPilingLevelInfo GetLevelInfo(int id)
	{
		return LevelMap[id];
	}

	private int GetUnlockTime(long time)
	{
		return (int)((double)time * TimeUtil.Instance.Millisecond);
	}

	private bool CheckTimeIsUnlock(int time)
	{
		return (double)time <= TimeUtil.Instance.GetServerTime();
	}

	public void ClearDungeonInfo()
	{
		CurLevelId = 0;
		CurBuffMap.Clear();
		BossPilingModel.Instance.InstKeyBuffList.Clear();
	}

	public void InitDungeon(int levelId, Dictionary<int, int> buffInfo)
	{
		CurLevelId = levelId;
		CurBuffMap.Clear();
		BossPilingModel.Instance.InstKeyBuffList.Clear();
		foreach (int key in buffInfo.Keys)
		{
			int value = buffInfo[key];
			CurBuffMap[key] = value;
		}
	}

	public void UpdateDungeonBuff(Dictionary<int, int> buffInfo)
	{
		foreach (int key in buffInfo.Keys)
		{
			int num = buffInfo[key];
			CurBuffMap.TryGetValue(key, out var value);
			BossPilingNewBuffInfo param = new BossPilingNewBuffInfo
			{
				BuffId = key,
				OldValue = value,
				NewValue = num,
				NeedAccelerate = (buffInfo.Count > 1)
			};
			BossPilingModel.Instance.InstBuffAcquireCount++;
			UiManager.Instance.OpenView(EUiViewName.BossPilingNewBuffTipsView, param);
			CurBuffMap[key] = num;
		}
	}

	public Dictionary<int, int> GetDungeonBuff()
	{
		return CurBuffMap;
	}

	public bool CheckLevelRedDot()
	{
		if (!GetPreGuideQuestFinishState())
		{
			if (IsUnLock())
			{
				return !LocalStorage.GetPlayer(ELocalStoragePlayerKey.BossPilingQuestClicked, defaultValue: false);
			}
			return false;
		}
		foreach (var (levelId, _) in LevelMap)
		{
			if (CheckLevelRedDotById(levelId))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckLevelRedDotById(int levelId)
	{
		LevelMap.TryGetValue(levelId, out BossPilingLevelInfo value);
		if (value == null || value.BossHp > 0 || !value.IsUnlock)
		{
			return false;
		}
		return !(LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.BossPilingLevelNew) ?? new HashSet<int>()).Contains(levelId);
	}

	public void ClearLevelRedDotById(int levelId)
	{
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.BossPilingLevelNew) ?? new HashSet<int>();
		hashSet.Add(levelId);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.BossPilingLevelNew, hashSet);
	}

	public void ClearLevelRedDot()
	{
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.BossPilingLevelNew) ?? new HashSet<int>();
		foreach (var (item, bossPilingLevelInfo2) in LevelMap)
		{
			if (bossPilingLevelInfo2.IsUnlock)
			{
				hashSet.Add(item);
			}
		}
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.BossPilingLevelNew, hashSet);
	}
}
