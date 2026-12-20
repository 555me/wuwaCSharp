using System.Collections.Generic;
using Aki.Protocol;

public class ActivityBpSnapshot
{
	private readonly HashSet<int> CommonTakeLevels;

	private readonly HashSet<int> LimitTakeLevels;

	public int ActivityId { get; }

	public int BpLevel { get; }

	public long BpExp { get; }

	public long NextNeedExp { get; }

	public ActivityBpSnapshot(ActivityBpInfo bpInfo)
	{
		ActivityId = bpInfo.ActivityId;
		BpLevel = bpInfo.BpLevel;
		BpExp = bpInfo.BpExp;
		NextNeedExp = bpInfo.NextNeedExp;
		CommonTakeLevels = new HashSet<int>((IEnumerable<int>)bpInfo.CommonTake);
		LimitTakeLevels = new HashSet<int>((IEnumerable<int>)bpInfo.LimitTake);
	}

	private ActivityBpSnapshot(ActivityBpSnapshot source, HashSet<int> commonTakeLevels, HashSet<int> limitTakeLevels)
	{
		ActivityId = source.ActivityId;
		BpLevel = source.BpLevel;
		BpExp = source.BpExp;
		NextNeedExp = source.NextNeedExp;
		CommonTakeLevels = commonTakeLevels;
		LimitTakeLevels = limitTakeLevels;
	}

	public bool IsTaken(int level, ActivityBpTargetRewardType type)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		if ((int)type != 1)
		{
			return CommonTakeLevels.Contains(level);
		}
		return LimitTakeLevels.Contains(level);
	}

	internal bool HasSameData(ActivityBpSnapshot other)
	{
		if (ActivityId == other.ActivityId && BpLevel == other.BpLevel && BpExp == other.BpExp && NextNeedExp == other.NextNeedExp && CommonTakeLevels.SetEquals(other.CommonTakeLevels))
		{
			return LimitTakeLevels.SetEquals(other.LimitTakeLevels);
		}
		return false;
	}

	internal ActivityBpSnapshot WithTaken(IEnumerable<int> commonLevels, IEnumerable<int> limitLevels)
	{
		HashSet<int> hashSet = new HashSet<int>(CommonTakeLevels);
		HashSet<int> hashSet2 = new HashSet<int>(LimitTakeLevels);
		bool flag = false;
		foreach (int commonLevel in commonLevels)
		{
			flag |= hashSet.Add(commonLevel);
		}
		foreach (int limitLevel in limitLevels)
		{
			flag |= hashSet2.Add(limitLevel);
		}
		if (!flag)
		{
			return this;
		}
		return new ActivityBpSnapshot(this, hashSet, hashSet2);
	}
}
