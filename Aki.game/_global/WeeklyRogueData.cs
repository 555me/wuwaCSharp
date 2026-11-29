using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class WeeklyRogueData : ActivityBaseData
{
	public int Score;

	public RogueWeeklyLastInfo? LastInstInfo;

	public List<RogueWeeklyAward>? AwardsInfoList;

	public int CycleId;

	public int WorldLevel;

	public int FreeCount;

	public int FreeCountMax;

	public override bool GetExDataRedPointShowState()
	{
		return false;
	}

	public bool GetRogueRedDotState()
	{
		if (!CheckIfInShowTime())
		{
			return false;
		}
		if (!HasScoreRewardEnable())
		{
			return HasNewCycle();
		}
		return true;
	}

	public bool SaveFirstCheckRedDotState()
	{
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, CycleId, 0, 0) == 1)
		{
			return true;
		}
		ActivityModel.Instance.SaveActivityData(Id, CycleId, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		EventSystem.Instance.Emit(EEventName.WeeklyRogueRedDotInfoRefresh);
		return false;
	}

	public bool HasNewCycle()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		if (IsScoreRewardAllReceive())
		{
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, CycleId, 0, 0) == 0;
	}

	public bool HasScoreRewardEnable()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if (AwardsInfoList == null)
		{
			return false;
		}
		foreach (RogueWeeklyAward awardsInfo in AwardsInfoList)
		{
			if ((int)awardsInfo.SignState == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsScoreRewardAllDone()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (AwardsInfoList == null)
		{
			return true;
		}
		foreach (RogueWeeklyAward awardsInfo in AwardsInfoList)
		{
			if ((int)awardsInfo.SignState == 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsScoreRewardAllReceive()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		if (AwardsInfoList == null)
		{
			return true;
		}
		foreach (RogueWeeklyAward awardsInfo in AwardsInfoList)
		{
			if ((int)awardsInfo.SignState != 2)
			{
				return false;
			}
		}
		return true;
	}

	public void SetScoreRewardState(int id, SignState state)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (AwardsInfoList == null)
		{
			return;
		}
		foreach (RogueWeeklyAward awardsInfo in AwardsInfoList)
		{
			if (awardsInfo.ConfigId == id)
			{
				awardsInfo.SignState = state;
				break;
			}
		}
	}

	public EActivityRewardState GetScoreRewardStateById(int id)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Invalid comparison between Unknown and I4
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		RogueWeeklyAward val = null;
		if (AwardsInfoList != null)
		{
			foreach (RogueWeeklyAward awardsInfo in AwardsInfoList)
			{
				if (awardsInfo.ConfigId == id)
				{
					val = awardsInfo;
					break;
				}
			}
		}
		if (val != null && (int)val.SignState == 2)
		{
			return EActivityRewardState.Claimed;
		}
		if (val != null && (int)val.SignState == 0)
		{
			return EActivityRewardState.Disabled;
		}
		return EActivityRewardState.Enable;
	}

	public Nullable GetCycleConfig()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueWeeklyCycleConfig = WeeklyRogueConfig.Instance.GetRogueWeeklyCycleConfig(CycleId);
		if (rogueWeeklyCycleConfig.HasValue)
		{
			return rogueWeeklyCycleConfig.Value;
		}
		return null;
	}

	public double GetCycleRemainTime()
	{
		return (double)EndShowTime - Time.Instance.ServerTimeStamp / 1000.0;
	}

	public int GetCycleBlackFlowerCost()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		if (FreeCount > 0)
		{
			return 0;
		}
		Nullable cycleConfig = GetCycleConfig();
		if (!cycleConfig.HasValue)
		{
			return 0;
		}
		int num = 999;
		int num2 = 0;
		RogueWeeklyCycle value = cycleConfig.Value;
		int blackFlowerCostLength = value.BlackFlowerCostLength;
		DicIntInt value2;
		for (int i = 0; i < blackFlowerCostLength; i++)
		{
			value = cycleConfig.Value;
			value2 = value.BlackFlowerCost(i).Value;
			int key = value2.Key;
			if (key < num)
			{
				num = key;
			}
			if (key > num2)
			{
				num2 = key;
			}
		}
		int result = 0;
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		int num3;
		if (curWorldLevel < num)
		{
			num3 = num;
		}
		else
		{
			num3 = ((curWorldLevel <= num2) ? curWorldLevel : num2);
		}
		for (int j = 0; j < blackFlowerCostLength; j++)
		{
			value = cycleConfig.Value;
			Nullable val = value.BlackFlowerCost(j);
			if (val.HasValue)
			{
				value2 = val.Value;
				if (value2.Key == num3)
				{
					value2 = val.Value;
					result = value2.Value;
					break;
				}
			}
		}
		return result;
	}

	public int GetLvInfo()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		Nullable cycleConfig = GetCycleConfig();
		if (!cycleConfig.HasValue)
		{
			return 0;
		}
		int num = 999;
		int num2 = 0;
		RogueWeeklyCycle value = cycleConfig.Value;
		int diffLength = value.DiffLength;
		DicIntInt value2;
		for (int i = 0; i < diffLength; i++)
		{
			value = cycleConfig.Value;
			value2 = value.Diff(i).Value;
			int key = value2.Key;
			if (key < num)
			{
				num = key;
			}
			if (key > num2)
			{
				num2 = key;
			}
		}
		int result = 0;
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		int num3;
		if (curWorldLevel < num)
		{
			num3 = num;
		}
		else
		{
			num3 = ((curWorldLevel <= num2) ? curWorldLevel : num2);
		}
		for (int j = 0; j < diffLength; j++)
		{
			value = cycleConfig.Value;
			Nullable val = value.Diff(j);
			if (val.HasValue)
			{
				value2 = val.Value;
				if (value2.Key == num3)
				{
					value2 = val.Value;
					result = value2.Value;
					break;
				}
			}
		}
		return result;
	}

	public int GetScoreRate()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable cycleConfig = GetCycleConfig();
		if (!cycleConfig.HasValue)
		{
			return 0;
		}
		RogueWeeklyCycle value = cycleConfig.Value;
		return (int)Math.Round((double)value.ScoreRate / 100.0);
	}

	public ICountDown GetCycleCountDownData()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		double num = GetCycleRemainTime();
		if (num <= 1.0)
		{
			num = 1.0;
		}
		ETimeType value = (ETimeType)((num >= 86400.0) ? 3 : ((!(num >= 3600.0)) ? 1 : 2));
		ETimeType value2 = (ETimeType)((num >= 86400.0) ? 2 : ((num >= 3600.0) ? 1 : 0));
		return TimeUtil.Instance.GetCountDownDataFormat2(num, value, value2);
	}

	public void OnQuestStateChange(int questId, QuestState state)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Invalid comparison between Unknown and I4
		if (!LocalConfig.HasValue)
		{
			return;
		}
		Activity value = LocalConfig.Value;
		int[] array = value.PreShowGuideQuest();
		bool flag = false;
		int[] array2 = array;
		for (int i = 0; i < array2.Length; i++)
		{
			if (array2[i] == questId)
			{
				flag = true;
				break;
			}
		}
		if (flag && (int)state >= 3)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
			EventSystem.Instance.Emit(EEventName.WeeklyRogueRedDotInfoRefresh);
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		RogueWeeklyData rogueWeeklyData = data.RogueWeeklyData;
		if (rogueWeeklyData == null)
		{
			Log.Instance.Error((ELogModule)265, (ELogAuthor)35, "WeeklyRogueData无周常数据", default(ReadOnlySpan<(string, object)>));
			return;
		}
		if (CheckIfInShowTime())
		{
			WeeklyRogueModel.Instance.CurrentActivityId = data.Id;
		}
		int cycleId = CycleId;
		CycleId = rogueWeeklyData.CycleId;
		if (cycleId != rogueWeeklyData.CycleId)
		{
			EventSystem.Instance.Emit(EEventName.WeeklyRogueCycleRefresh);
		}
		LastInstInfo = rogueWeeklyData.RogueWeeklyLastInfo;
		Score = rogueWeeklyData.Score;
		AwardsInfoList = new List<RogueWeeklyAward>();
		foreach (RogueWeeklyAward rogueWeeklyAward in rogueWeeklyData.RogueWeeklyAwards)
		{
			AwardsInfoList.Add(rogueWeeklyAward);
		}
		WorldLevel = rogueWeeklyData.CurWorldLevel;
		FreeCount = Math.Max(0, rogueWeeklyData.MaxFreeCount - rogueWeeklyData.UseFreeCount);
		FreeCountMax = rogueWeeklyData.MaxFreeCount;
		EventSystem.Instance.Emit(EEventName.WeeklyRogueRedDotInfoRefresh);
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		if (!IsUnLock())
		{
			return false;
		}
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		if (AwardsInfoList == null)
		{
			return false;
		}
		foreach (RogueWeeklyAward awardsInfo in AwardsInfoList)
		{
			if ((int)awardsInfo.SignState != 2)
			{
				return false;
			}
		}
		return true;
	}
}
