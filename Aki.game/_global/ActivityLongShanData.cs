using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.LongShan;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.SkipInterface;
using Google.Protobuf.Collections;

public class ActivityLongShanData : ActivityBaseData
{
	private const int TASK_FINISH_PERCENT = 100;

	public int[]? StageIds;

	private Dictionary<int, LongShanStageInfo>? Stages;

	public int[] ScoreRewardIds = Array.Empty<int>();

	private readonly Dictionary<int, LongShanScoreRewardData> ScoreRewards = new Dictionary<int, LongShanScoreRewardData>();

	public int ScoreItemId;

	public int ScoreItemTotal;

	protected override void OnInit(ActivityData data)
	{
		InitScoreReward();
	}

	protected override void PhraseEx(ActivityData data)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Stages?.Clear();
		Stages = Stages ?? new Dictionary<int, LongShanStageInfo>();
		StageIds = Array.Empty<int>();
		IReadOnlyList<LongShanStage> configList = ConfigLongShanStageAll.GetConfigList(Id, true);
		if (configList != null)
		{
			List<int> list = new List<int>();
			foreach (LongShanStage item in configList)
			{
				LongShanStage current = item;
				list.Add(current.Id);
				LongShanStageInfo val = null;
				LongShanActivity longShanActivityData = data.LongShanActivityData;
				if (((longShanActivityData != null) ? longShanActivityData.Stages : null) != null)
				{
					foreach (LongShanStageInfo stage in data.LongShanActivityData.Stages)
					{
						if (stage.Id == current.Id)
						{
							val = stage;
							break;
						}
					}
				}
				if (val != null)
				{
					LongShanStageInfo value = new LongShanStageInfo(val);
					Stages[current.Id] = value;
				}
			}
			StageIds = list.ToArray();
		}
		LongShanActivity longShanActivityData2 = data.LongShanActivityData;
		RepeatedField<int> val2 = ((longShanActivityData2 != null) ? longShanActivityData2.ScoreRewardedIds : null);
		if (val2 == null)
		{
			return;
		}
		foreach (int item2 in val2)
		{
			LongShanScoreRewardData scoreRewardDataById = GetScoreRewardDataById(item2);
			if (scoreRewardDataById == null)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("ActivityId", Id);
				buffer[1] = ("RewardId", item2);
				instance.Warn((ELogModule)199, (ELogAuthor)72, "[LongShanActivity] 奖励Id不存在", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				scoreRewardDataById.Achieved = true;
			}
		}
	}

	public void InitScoreReward()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		ScoreRewards.Clear();
		ScoreRewardIds = Array.Empty<int>();
		IReadOnlyList<LongShanScoreReward> obj = ConfigLongShanScoreRewardByActivityId.GetConfigList(Id, true) ?? Array.Empty<LongShanScoreReward>();
		List<int> list = new List<int>();
		foreach (LongShanScoreReward item in obj)
		{
			LongShanScoreReward current = item;
			list.Add(current.Id);
			LongShanScoreRewardData longShanScoreRewardData = new LongShanScoreRewardData();
			longShanScoreRewardData.Id = current.Id;
			longShanScoreRewardData.Goal = current.Score;
			longShanScoreRewardData.DropId = current.DropId;
			longShanScoreRewardData.GetCurrentScore = GetScoreItemCount;
			ScoreItemId = current.ItemId;
			ScoreItemTotal = Math.Max(ScoreItemTotal, longShanScoreRewardData.Goal);
			ScoreRewards[current.Id] = longShanScoreRewardData;
		}
		ScoreRewardIds = list.ToArray();
	}

	public void UpdateStage(IReadOnlyList<LongShanStageInfo> stageInfos)
	{
		foreach (LongShanStageInfo stageInfo in stageInfos)
		{
			if (Stages.TryGetValue(stageInfo.Id, out LongShanStageInfo value) && value != null)
			{
				LongShanStageInfo longShanStageInfo = new LongShanStageInfo(stageInfo);
				Stages[stageInfo.Id] = longShanStageInfo;
				OnStageInfoChange(value, longShanStageInfo);
			}
		}
		EventSystem.Instance.Emit(EEventName.LongShanUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void OnStageInfoChange(LongShanStageInfo oldStage, LongShanStageInfo newStage)
	{
		foreach (KeyValuePair<int, LongShanTaskInfo> item in oldStage.TaskInfoMap)
		{
			int key = item.Key;
			LongShanTaskInfo value = item.Value;
			if (newStage.TaskInfoMap.TryGetValue(key, out LongShanTaskInfo value2))
			{
				OnStageTaskInfoChange(key, value, value2);
			}
		}
	}

	public void OnStageTaskInfoChange(int taskId, LongShanTaskInfo oldTask, LongShanTaskInfo newTask)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (oldTask.IsFinished || !newTask.IsFinished)
		{
			return;
		}
		LongShanTask value = ConfigLongShanTaskById.GetConfig(taskId, true).Value;
		int jumpId = value.JumpId;
		if (jumpId <= 0)
		{
			return;
		}
		Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(jumpId);
		if (accessPathConfig.HasValue)
		{
			AccessPath value2 = accessPathConfig.Value;
			if (value2.SkipName == 8)
			{
				value2 = accessPathConfig.Value;
				int value3 = int.Parse(value2.Val1);
				MapModel.Instance.RemoveMapMarksByConfigId(EMarkType.Entity, value3);
			}
		}
	}

	public void UpdateScoreRewardStatus(IReadOnlyList<int> ids)
	{
		foreach (int id in ids)
		{
			LongShanScoreRewardData scoreRewardDataById = GetScoreRewardDataById(id);
			if (scoreRewardDataById != null)
			{
				scoreRewardDataById.Achieved = true;
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public LongShanStageInfo? GetStageInfoById(int id)
	{
		if (Stages == null || !Stages.TryGetValue(id, out LongShanStageInfo value))
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)72, "龙山活动阶段数据为空", new ReadOnlySpan<(string, object)>(("stageId", (object)id)));
			return null;
		}
		if (value.ProtoStageInfo == null)
		{
			return null;
		}
		if (!value.ProtoStageInfo.Unlock)
		{
			return null;
		}
		return value.ProtoStageInfo;
	}

	public LongShanStageInfo GetStageInfoByIdIncludeLock(int id)
	{
		if (Stages != null && Stages.TryGetValue(id, out LongShanStageInfo value) && value != null && value.ProtoStageInfo != null)
		{
			return value.ProtoStageInfo;
		}
		Log.Instance.Error((ELogModule)199, (ELogAuthor)72, "龙山活动阶段数据为空", new ReadOnlySpan<(string, object)>(("stageId", (object)id)));
		return null;
	}

	public List<int> GetFinishedAndUnclaimedTasksByStageId(int stageId)
	{
		LongShanStageInfo stageInfoById = GetStageInfoById(stageId);
		if (stageInfoById == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (LongShanTaskInfo task in stageInfoById.Tasks)
		{
			if (task.IsFinished && !task.IsTaken)
			{
				list.Add(task.Id);
			}
		}
		return list;
	}

	public int TaskSort(LongShanTaskInfo a, LongShanTaskInfo b)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		if (a.IsTaken != b.IsTaken)
		{
			if (!a.IsTaken)
			{
				return -1;
			}
			return 1;
		}
		if (a.IsFinished != b.IsFinished)
		{
			if (!a.IsFinished)
			{
				return 1;
			}
			return -1;
		}
		LongShanTask value = ConfigLongShanTaskById.GetConfig(a.Id, true).Value;
		int sortId = value.SortId;
		value = ConfigLongShanTaskById.GetConfig(b.Id, true).Value;
		int sortId2 = value.SortId;
		if (sortId != sortId2)
		{
			return sortId - sortId2;
		}
		return a.Id - b.Id;
	}

	public int GetProgress(int id)
	{
		LongShanStageInfo stageInfoById = GetStageInfoById(id);
		if (stageInfoById == null)
		{
			return 0;
		}
		int num = 0;
		if (stageInfoById.Tasks != null)
		{
			foreach (LongShanTaskInfo task in stageInfoById.Tasks)
			{
				if (task.IsTaken)
				{
					num++;
				}
			}
		}
		return (int)Math.Ceiling((float)num * 1f / (float)stageInfoById.Tasks.Count * 100f);
	}

	public bool IsStageUnlock(int stageId)
	{
		bool flag = IsStageReachOpenTime(stageId);
		LongShanStageInfo stageInfoByIdIncludeLock = GetStageInfoByIdIncludeLock(stageId);
		return (stageInfoByIdIncludeLock != null && stageInfoByIdIncludeLock.Unlock) & flag;
	}

	public bool IsStageReachOpenTime(int stageId)
	{
		LongShanStageInfo stageInfoByIdIncludeLock = GetStageInfoByIdIncludeLock(stageId);
		if (stageInfoByIdIncludeLock == null)
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)72, "龙山活动阶段数据为空", new ReadOnlySpan<(string, object)>(("stageId", (object)stageId)));
			return false;
		}
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		long beginOpenTime = stageInfoByIdIncludeLock.BeginOpenTime;
		if (beginOpenTime == 0L)
		{
			return true;
		}
		return (double)beginOpenTime < serverTimeStamp;
	}

	public float GetScoreRewardRelativeProgress(int scoreRewardId)
	{
		List<LongShanScoreRewardData> allScoreRewardData = GetAllScoreRewardData();
		int num = allScoreRewardData.FindIndex((LongShanScoreRewardData data) => data.Id == scoreRewardId);
		int goal = allScoreRewardData[num].Goal;
		int num2 = num - 1;
		int num3 = 0;
		if (num2 >= 0)
		{
			num3 = allScoreRewardData[num2].Goal;
		}
		return (float)(GetScoreItemCount() - num3) / (float)(goal - num3);
	}

	public bool CheckStageRed(int id)
	{
		LongShanStageInfo stageInfoById = GetStageInfoById(id);
		if (stageInfoById == null)
		{
			return false;
		}
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, id, 0, 0) == 0)
		{
			return true;
		}
		if (stageInfoById.Tasks != null)
		{
			foreach (LongShanTaskInfo task in stageInfoById.Tasks)
			{
				if (task.IsFinished && !task.IsTaken)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void SaveNewStageFlag(int stageId)
	{
		ActivityModel.Instance.SaveActivityData(Id, stageId, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool CheckAnyStageRed()
	{
		if (StageIds != null)
		{
			int[] stageIds = StageIds;
			foreach (int id in stageIds)
			{
				if (CheckStageRed(id))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckScoreRewardRedDot()
	{
		return NoLinq.Any<LongShanScoreRewardData>((IEnumerable<LongShanScoreRewardData>)ScoreRewards.Values, (Func<LongShanScoreRewardData, bool>)((LongShanScoreRewardData data) => data.GetState() == EActivityTaskState.FinishedAndUnclaimed));
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!CheckAnyStageRed())
		{
			return CheckScoreRewardRedDot();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (!NoLinq.All<LongShanScoreRewardData>((IEnumerable<LongShanScoreRewardData>)ScoreRewards.Values, (Func<LongShanScoreRewardData, bool>)((LongShanScoreRewardData data) => data.GetState() == EActivityTaskState.FinishedAndClaimed)))
		{
			return false;
		}
		if (StageIds != null)
		{
			int[] stageIds = StageIds;
			foreach (int id in stageIds)
			{
				if (GetProgress(id) != 100)
				{
					return false;
				}
			}
		}
		return true;
	}

	public List<LongShanScoreRewardData> GetAllScoreRewardData()
	{
		return NoLinq.SortToList<LongShanScoreRewardData>((IEnumerable<LongShanScoreRewardData>)ScoreRewards.Values, (Comparison<LongShanScoreRewardData>)((LongShanScoreRewardData left, LongShanScoreRewardData right) => left.Goal.CompareTo(right.Goal)));
	}

	public LongShanScoreRewardData GetScoreRewardDataById(int id)
	{
		ScoreRewards.TryGetValue(id, out LongShanScoreRewardData value);
		return value;
	}

	public int GetScoreItemCount()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(ScoreItemId);
	}

	public int[] GetAllAvailableScoreRewardIds()
	{
		List<int> list = new List<int>();
		foreach (LongShanScoreRewardData allScoreRewardDatum in GetAllScoreRewardData())
		{
			if (allScoreRewardDatum.GetState() == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(allScoreRewardDatum.Id);
			}
		}
		return list.ToArray();
	}
}
