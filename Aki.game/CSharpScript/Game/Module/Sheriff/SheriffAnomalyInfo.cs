using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map;

namespace CSharpScript.Game.Module.Sheriff;

public class SheriffAnomalyInfo
{
	public int ZoneId;

	public int AnomalyId;

	public List<int> ClueIds = new List<int>();

	public List<int> ProgressIds = new List<int>();

	public int EndingId;

	public long EndingTime;

	public int Progress;

	public ESheriffAnomalyState State;

	public bool IsActivated;

	public int CriminalId;

	public bool IsUnlocked;

	public int MarkId;

	protected bool HasInit;

	public bool NeedOpenReport;

	public void UpdateByProto(SheriffAnomalyInfo proto, int? zoneId = null)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		if (zoneId.HasValue)
		{
			ZoneId = zoneId.Value;
		}
		AnomalyId = proto.AnomalyId;
		ClueIds = ((proto.ClueIds != null) ? new List<int>((IEnumerable<int>)proto.ClueIds) : ClueIds);
		if (proto.ProgressIds != null)
		{
			DoProgressIdLogic((IEnumerable<int>)proto.ProgressIds);
		}
		Progress = CalAnomalyProgress();
		EndingId = proto.EndingId;
		long num = proto.CompleteTime / 1000;
		Nullable anomalyConfigById = SheriffConfig.Instance.GetAnomalyConfigById(AnomalyId);
		int num2;
		SheriffAnomaly valueOrDefault;
		if (!anomalyConfigById.HasValue)
		{
			num2 = 1;
		}
		else
		{
			valueOrDefault = anomalyConfigById.GetValueOrDefault();
			num2 = ((valueOrDefault.MarkId != 0) ? 1 : 0);
		}
		bool flag = (byte)num2 != 0;
		NeedOpenReport = (HasInit && EndingTime == 0L && num != 0) & flag;
		HasInit = true;
		EndingTime = num;
		IsActivated = proto.IsActivated;
		Nullable anomalyConfigById2 = SheriffConfig.Instance.GetAnomalyConfigById(AnomalyId);
		int criminalId;
		if (!anomalyConfigById2.HasValue)
		{
			criminalId = 0;
		}
		else
		{
			valueOrDefault = anomalyConfigById2.GetValueOrDefault();
			criminalId = valueOrDefault.CriminalId;
		}
		CriminalId = criminalId;
		int markId;
		if (!anomalyConfigById2.HasValue)
		{
			markId = 0;
		}
		else
		{
			valueOrDefault = anomalyConfigById2.GetValueOrDefault();
			markId = valueOrDefault.MarkId;
		}
		MarkId = markId;
		IsUnlocked = proto.IsUnlocked;
		State = CalAnomalyState();
	}

	protected void DoProgressIdLogic(IEnumerable<int> progressIds)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		ProgressIds.Clear();
		Dictionary<int, (int, int)> dictionary = new Dictionary<int, (int, int)>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int progressId in progressIds)
		{
			SheriffProgress value = SheriffConfig.Instance.GetProgressConfigById(progressId).Value;
			if (value.GroupId != 0)
			{
				if (dictionary.ContainsKey(value.GroupId))
				{
					if (dictionary[value.GroupId].Item2 < value.GroupPriority)
					{
						dictionary[value.GroupId] = (progressId, value.GroupPriority);
					}
				}
				else
				{
					dictionary[value.GroupId] = (progressId, value.GroupPriority);
				}
			}
			else
			{
				hashSet.Add(progressId);
			}
		}
		foreach (KeyValuePair<int, (int, int)> item in dictionary)
		{
			hashSet.Add(item.Value.Item1);
		}
		foreach (int progressId2 in progressIds)
		{
			if (hashSet.Contains(progressId2))
			{
				ProgressIds.Add(progressId2);
			}
		}
	}

	private int CalAnomalyProgress()
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (int progressId in ProgressIds)
		{
			Nullable progressConfigById = SheriffConfig.Instance.GetProgressConfigById(progressId);
			if (progressConfigById.HasValue)
			{
				int val = num;
				SheriffProgress value = progressConfigById.Value;
				num = Math.Max(val, value.Percent);
			}
		}
		return num;
	}

	public ESheriffAnomalyState CalAnomalyState()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		Nullable anomalyConfigById = SheriffConfig.Instance.GetAnomalyConfigById(AnomalyId);
		if (!anomalyConfigById.HasValue)
		{
			return ESheriffAnomalyState.Lock;
		}
		if (!IsUnlocked)
		{
			return ESheriffAnomalyState.Lock;
		}
		if (EndingTime > 0)
		{
			return ESheriffAnomalyState.Completed;
		}
		bool flag = false;
		SheriffAnomaly value = anomalyConfigById.Value;
		foreach (int item in value.UnlockMarkIdsIter())
		{
			if (MapModel.Instance.IsTeleportLocked(item))
			{
				flag = true;
				break;
			}
		}
		if (!IsActivated & flag)
		{
			return ESheriffAnomalyState.UnActivated;
		}
		if (Progress == 0)
		{
			return ESheriffAnomalyState.UnOpened;
		}
		return ESheriffAnomalyState.Opened;
	}
}
