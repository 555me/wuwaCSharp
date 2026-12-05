using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity;

public class GuQinActivityTaskData
{
	public int Id;

	public ConditionTaskState TaskState;

	public int ActivityId;

	public bool Rewarded
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Invalid comparison between Unknown and I4
			return (int)TaskState == 2;
		}
	}

	public GuQinActivityTask GetConfig()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return GuQinActivityConfig.Instance.GetGuQinActivityTaskById(Id);
	}

	public bool GetIsRedDot()
	{
		if (!GetIsUnlockRedDot())
		{
			return GetIsRewardRedDot();
		}
		return true;
	}

	public bool GetIsUnlockRedDot()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Invalid comparison between Unknown and I4
		GuQinActivityTask config = GetConfig();
		int questId = config.QuestId;
		if ((int)(QuestNewModel.Instance?.GetQuestState(questId)).GetValueOrDefault() != 2)
		{
			return false;
		}
		if (ActivityModel.Instance.GetActivityCacheData(ActivityId, 1, 0, 0, Id) == 1)
		{
			return true;
		}
		return false;
	}

	public bool GetIsRewardRedDot()
	{
		if (GetStatus() == EGuQinActivityTaskStatus.Completed && !Rewarded)
		{
			return true;
		}
		return false;
	}

	public string GetLockTip()
	{
		if (!GetIsTimeUnlock())
		{
			return ActivityModel.Instance.GetRemainTimeText(GetQuestUnlockStamp(), ConfigMultiTextLang.GetLocalTextNew("GuQinActivity_UnlockTimeTips", (string)null));
		}
		if (!GetIsPreQuestUnlock())
		{
			return ConfigMultiTextLang.GetLocalTextNew("GuQinActivity_PreQuestUnfinishedTips", (string)null);
		}
		return "";
	}

	public EGuQinActivityTaskStatus GetStatus()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		QuestNewModel instance = QuestNewModel.Instance;
		GuQinActivityTask config = GetConfig();
		if ((int)instance.GetQuestState(config.QuestId) < 2)
		{
			return EGuQinActivityTaskStatus.Lock;
		}
		if ((int)TaskState == 0)
		{
			return EGuQinActivityTaskStatus.Progressing;
		}
		return EGuQinActivityTaskStatus.Completed;
	}

	private long GetQuestUnlockStamp()
	{
		DateTime localDateTime = DateTimeOffset.FromUnixTimeSeconds(ActivityModel.Instance.GetActivityById(ActivityId).BeginOpenTime).LocalDateTime;
		localDateTime = new DateTime(localDateTime.Year, localDateTime.Month, localDateTime.Day, TimeUtil.Instance.CrossDayHour, localDateTime.Minute, localDateTime.Second, localDateTime.Millisecond, DateTimeKind.Local);
		long num = new DateTimeOffset(localDateTime).ToUnixTimeSeconds();
		int openDay = GetOpenDay();
		return num + openDay * TimeUtil.Instance.OneDaySeconds;
	}

	public bool GetIsTimeUnlock()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		long questUnlockStamp = GetQuestUnlockStamp();
		if (serverTime >= (double)questUnlockStamp)
		{
			return true;
		}
		return false;
	}

	public int GetOpenDay()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		GuQinActivityTask guQinActivityTaskById = GuQinActivityConfig.Instance.GetGuQinActivityTaskById(Id);
		return guQinActivityTaskById.OpenDay;
	}

	public bool GetIsPreQuestUnlock()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Invalid comparison between Unknown and I4
		GuQinActivityTask config = GetConfig();
		int preQuestId = config.PreQuestId;
		if (preQuestId == 0)
		{
			return true;
		}
		if ((int)QuestNewModel.Instance.GetQuestState(preQuestId) == 3)
		{
			return true;
		}
		return false;
	}
}
