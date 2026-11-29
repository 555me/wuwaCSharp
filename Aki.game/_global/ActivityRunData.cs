using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

public class ActivityRunData(int activityId) : ActivityExData(activityId)
{
	private int IdInternal;

	private List<int> TakenScoresIndex = new List<int>();

	private int MaxScore;

	private int MinTime;

	private int CurrentScore;

	private int CurrentTime;

	private bool IsOpen;

	private long BeginOpenTimeInternal;

	private long EndOpenTimeInternal;

	private Dictionary<int, (int, int)>? ScoreRewardMap;

	public int Id => IdInternal;

	public long BeginOpenTime => BeginOpenTimeInternal;

	public long EndOpenTime => EndOpenTimeInternal;

	public int GetMaxScore()
	{
		return MaxScore;
	}

	public int GetMiniTime()
	{
		return MinTime;
	}

	public bool GetRedPoint()
	{
		if (!GetIsShow())
		{
			return false;
		}
		if (GetChallengeNewLocalRedPoint())
		{
			return true;
		}
		if (GetScoreRedPoint())
		{
			return true;
		}
		return false;
	}

	public List<int> GetScoreArray()
	{
		List<int> list = new List<int>();
		if (ScoreRewardMap != null)
		{
			foreach (var value in ScoreRewardMap.Values)
			{
				list.Add(value.Item1);
			}
		}
		return list;
	}

	public int GetScoreIndexScore(int scoreIndex)
	{
		if (ScoreRewardMap != null && ScoreRewardMap.TryGetValue(scoreIndex, out var value))
		{
			return value.Item1;
		}
		return 0;
	}

	public List<TItem> GetScoreIndexPreviewItem(int index)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if (ScoreRewardMap != null)
		{
			list = new List<int>(ScoreRewardMap.Keys);
		}
		int count = list.Count;
		int num = 0;
		for (int i = 0; i < count; i++)
		{
			if (list[i] == index)
			{
				num = ScoreRewardMap[list[i]].Item2;
				break;
			}
		}
		List<TItem> list2 = new List<TItem>();
		if (num > 0)
		{
			Nullable dropPackage = RewardConfig.Instance.GetDropPackage(num);
			object obj;
			if (!dropPackage.HasValue)
			{
				obj = null;
			}
			else
			{
				DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
				obj = valueOrDefault.DropPreview();
			}
			Dictionary<int, int> dictionary = (Dictionary<int, int>)obj;
			if (dictionary != null)
			{
				foreach (var (itemId, count2) in dictionary)
				{
					TItem item = new TItem(new InventoryDefine.GetItemData(itemId, 0), count2);
					list2.Add(item);
				}
			}
		}
		return list2;
	}

	public int GetScoreIndex(int score)
	{
		List<int> list = new List<int>();
		if (ScoreRewardMap != null)
		{
			list = new List<int>(ScoreRewardMap.Keys);
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (ScoreRewardMap != null && ScoreRewardMap.TryGetValue(i, out var value) && score == value.Item1)
			{
				return i;
			}
		}
		return 0;
	}

	public EActivityRunStateEnum GetScoreIndexCannotGetReward(int index)
	{
		List<int> list = new List<int>();
		if (ScoreRewardMap != null)
		{
			list = new List<int>(ScoreRewardMap.Keys);
		}
		long num = 0L;
		if (ScoreRewardMap != null && ScoreRewardMap.TryGetValue(index, out var value))
		{
			num = value.Item1;
		}
		if (MaxScore >= num)
		{
			if (!TakenScoresIndex.Contains(list[index]))
			{
				return EActivityRunStateEnum.CanGetReward;
			}
			return EActivityRunStateEnum.HaveGetReward;
		}
		return EActivityRunStateEnum.UnFinished;
	}

	private bool GetScoreRedPoint()
	{
		List<int> list = new List<int>();
		if (ScoreRewardMap != null)
		{
			list = new List<int>(ScoreRewardMap.Keys);
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (GetScoreIndexCannotGetReward(i) == EActivityRunStateEnum.CanGetReward)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetIfRewardAllFinished()
	{
		List<int> list = new List<int>();
		if (ScoreRewardMap != null)
		{
			list = new List<int>(ScoreRewardMap.Keys);
		}
		int count = list.Count;
		for (int i = 0; i < count; i++)
		{
			if (GetScoreIndexCannotGetReward(i) != EActivityRunStateEnum.HaveGetReward)
			{
				return false;
			}
		}
		return true;
	}

	public string GetTitle()
	{
		return ActivityRunConfig.Instance.GetActivityRunTitle(IdInternal);
	}

	public long GetMarkId()
	{
		return ActivityRunConfig.Instance.GetActivityRunMarkId(IdInternal);
	}

	public string GetBackgroundTexturePath()
	{
		return ActivityRunConfig.Instance.GetActivityRunTexture(IdInternal);
	}

	public void SetChallengeLocalRedPointState(bool state)
	{
		ActivityModel.Instance.SaveActivityData(ActivityId, IdInternal, 0, 0, state ? 1 : 0);
		EventSystem.Instance.Emit(EEventName.RefreshRunActivityRedDot, IdInternal);
		RefreshActivityRedPoint();
	}

	public bool GetChallengeNewLocalRedPoint()
	{
		return ActivityModel.Instance.GetActivityCacheData(ActivityId, 1, IdInternal, 0, 0) == 1;
	}

	public bool GetIsShow()
	{
		if (IsOpen && CheckIfInShowTime())
		{
			return true;
		}
		return false;
	}

	public void SetIsOpen(bool state)
	{
		IsOpen = state;
	}

	public void OnGetScoreReward(int scoreIndex)
	{
		if (!TakenScoresIndex.Contains(scoreIndex))
		{
			TakenScoresIndex.Add(scoreIndex);
			EventSystem.Instance.Emit(EEventName.RefreshRunActivityRedDot, IdInternal);
			RefreshActivityRedPoint();
		}
	}

	public bool CheckIfInShowTime()
	{
		if (BeginOpenTime == 0L && EndOpenTime == 0L)
		{
			return true;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= (double)BeginOpenTime && serverTime <= (double)EndOpenTime)
		{
			return true;
		}
		return false;
	}

	public void OnChallengeEnd(ParkourChallengeEndNotify data)
	{
		CurrentScore = data.Score;
		CurrentTime = data.Duration;
		if (CurrentScore > MaxScore)
		{
			MaxScore = CurrentScore;
		}
		if (CurrentTime < MinTime || MinTime == 0)
		{
			MinTime = CurrentTime;
		}
		EventSystem.Instance.Emit(EEventName.RefreshRunActivityRedDot, IdInternal);
		RefreshActivityRedPoint();
	}

	public void Phrase(object data)
	{
		ParkourChallenge val = (ParkourChallenge)((data is ParkourChallenge) ? data : null);
		if (val != null)
		{
			IdInternal = val.ChallengeId;
			TakenScoresIndex = new List<int>();
			if (val.TakenScoreIndex != null)
			{
				foreach (int item in val.TakenScoreIndex)
				{
					TakenScoresIndex.Add(item);
				}
			}
			MaxScore = val.MaxScore;
			MinTime = val.MinDuration;
		}
		else
		{
			ParkourActivityChallenge val2 = (ParkourActivityChallenge)((data is ParkourActivityChallenge) ? data : null);
			if (val2 != null)
			{
				IdInternal = val2.ChallengeId;
				BeginOpenTimeInternal = val2.BeginTime;
				EndOpenTimeInternal = val2.EndTime;
			}
		}
		if (ScoreRewardMap == null)
		{
			ScoreRewardMap = ActivityRunConfig.Instance.GetActivityRunScoreMap(IdInternal);
		}
		EventSystem.Instance.Emit(EEventName.RefreshRunActivityRedDot, IdInternal);
		RefreshActivityRedPoint();
	}
}
