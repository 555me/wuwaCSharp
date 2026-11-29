using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.CiacconaGal;

public class CiacconaGalActivityData
{
	private int Inspiration;

	private long? RefreshTimestamp;

	private bool State2Unlocked;

	private bool State3Unlocked;

	private long EndTimeInternal;

	private long RewardEndTimeInternal;

	private long RewardStartTimeInternal;

	private CiacconaActivityPbData? ServerData;

	private CiacconaActivityConfig Config;

	public int Id => Config.Id;

	public int[] SlotIds => Config.Slots();

	public int InspirationCount => Inspiration;

	public int MaxInspirationCount => Config.InspirationMaxValue;

	public long RefreshTime => RefreshTimestamp.GetValueOrDefault();

	public bool State2Unlock => State2Unlocked;

	public bool State3Unlock => State3Unlocked;

	public long EndTime => EndTimeInternal;

	public int RecommendQuestId => Config.RecommendQuestId;

	public string RecommendQuestTipsTextId => Config.RecommendQuestTips;

	public long RewardEndTime => RewardEndTimeInternal;

	public long RewardStartTime => RewardStartTimeInternal;

	public bool IsInRewardTime => TimeUtil.Instance.IsInTimeSpan(RewardStartTime, RewardEndTime);

	public string? RewardRemainTimeStr
	{
		get
		{
			double remainTime = (double)RewardEndTime - TimeUtil.Instance.GetServerTimeStamp() * TimeUtil.Instance.Millisecond;
			return TimeUtil.Instance.GetRemainTimeDataFormat3(remainTime).CountDownText;
		}
	}

	public ECiacconaGalActivityState State
	{
		get
		{
			if (State3Unlock)
			{
				return ECiacconaGalActivityState.SubEndingFinish;
			}
			if (State2Unlock)
			{
				return ECiacconaGalActivityState.TaskFinish;
			}
			return ECiacconaGalActivityState.Init;
		}
	}

	public int FinishedSubEndingCount
	{
		get
		{
			int num = 0;
			if (ServerData == null)
			{
				return num;
			}
			foreach (CiacconaChapterPbData chapterData in ServerData.ChapterDatas)
			{
				foreach (CiacconaChapterResultPbData resultData in chapterData.ResultDatas)
				{
					if (resultData.Finish)
					{
						num++;
					}
				}
			}
			return num;
		}
	}

	public int TotalSubEndingCount
	{
		get
		{
			int num = 1;
			if (ServerData == null)
			{
				return num;
			}
			foreach (CiacconaChapterPbData chapterData in ServerData.ChapterDatas)
			{
				num += chapterData.ResultDatas.Count;
			}
			return num;
		}
	}

	public string? RemainTimeToNextRefreshStr
	{
		get
		{
			double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
			double num = (double)RefreshTime - serverTimeStamp * TimeUtil.Instance.Millisecond;
			if (num < TimeUtil.Instance.Hour)
			{
				return TimeUtil.Instance.GetRemainTimeDataFormat4(num).CountDownText;
			}
			return TimeUtil.Instance.GetRemainTimeDataFormat3(num).CountDownText;
		}
	}

	public CiacconaGalActivityData(CiacconaActivityConfig config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public void UpdateByServerData(CiacconaActivityPbData data)
	{
		ServerData = data;
		UpdateInspirationData(data.InspirationData);
		State2Unlocked = data.State1Unlock;
		State3Unlocked = data.State2Unlock;
		RewardStartTimeInternal = data.LimitedStartTime;
		RewardEndTimeInternal = data.LimitedEndTime;
	}

	public void UpdateInspirationData(CiacconaInspirationPbData? data)
	{
		if (data != null)
		{
			Inspiration = data.Inspiration;
			RefreshTimestamp = data.RefreshTime;
		}
	}

	public void UpdateState(CiacconaActivityStateUnlockUpdateNotify data)
	{
		State2Unlocked = data.State1Unlock;
		State3Unlocked = data.State2Unlock;
	}

	public void UpdateEndTime(long endTime)
	{
		EndTimeInternal = endTime;
	}
}
