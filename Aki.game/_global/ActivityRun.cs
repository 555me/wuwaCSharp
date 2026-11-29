using System.Collections.Generic;
using Aki.Protocol;

public class ActivityRun : ActivityBaseData
{
	private const int ACTIVITYSELECTCACHEKEY = -256;

	private readonly Dictionary<long, long> ChallengeActivityMap = new Dictionary<long, long>();

	private List<ActivityRunData> CurrentChallenges = new List<ActivityRunData>();

	protected override void PhraseEx(ActivityData data)
	{
		CurrentChallenges = new List<ActivityRunData>();
		ParkourActivity parkourActivity = data.ParkourActivity;
		if (((parkourActivity != null) ? parkourActivity.Challenges : null) == null)
		{
			return;
		}
		foreach (ParkourActivityChallenge challenge in data.ParkourActivity.Challenges)
		{
			ActivityRunData activityRunData = ActivityRunModel.Instance.CreateActivityRunData(data.Id, challenge.ChallengeId);
			activityRunData.Phrase(challenge);
			CurrentChallenges.Add(activityRunData);
			ChallengeActivityMap[challenge.ChallengeId] = data.Id;
		}
	}

	public long GetChallengeActivityId(long challengeId)
	{
		if (ChallengeActivityMap.TryGetValue(challengeId, out var value))
		{
			return value;
		}
		return 0L;
	}

	public List<ActivityRunData> GetChallengeDataArray()
	{
		return CurrentChallenges;
	}

	public void SetActivityContentIndex(int index)
	{
		ActivityModel.Instance.SaveActivityData(Id, -256, Id, 0, index);
	}

	public int GetActivityContentIndex()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, -256, Id, 0);
	}

	public override bool GetExDataRedPointShowState()
	{
		int count = CurrentChallenges.Count;
		for (int i = 0; i < count; i++)
		{
			if (CurrentChallenges[i].GetRedPoint())
			{
				return true;
			}
		}
		return false;
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public bool IfAllFinish()
	{
		int count = CurrentChallenges.Count;
		for (int i = 0; i < count; i++)
		{
			if (!CurrentChallenges[i].GetIfRewardAllFinished())
			{
				return false;
			}
		}
		return true;
	}
}
