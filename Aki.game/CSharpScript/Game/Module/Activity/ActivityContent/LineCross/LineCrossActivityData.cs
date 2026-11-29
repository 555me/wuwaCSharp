using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.LineCross;

public class LineCrossActivityData : ActivityBaseData
{
	private readonly Dictionary<int, LineCrossChallengeData> ChallengeMap = new Dictionary<int, LineCrossChallengeData>();

	protected override void PhraseEx(ActivityData data)
	{
		LineCrossActivityData lineCrossActivityData = data.LineCrossActivityData;
		if (((lineCrossActivityData != null) ? lineCrossActivityData.Challenges : null) == null)
		{
			return;
		}
		foreach (LineCrossChallengeData challenge in lineCrossActivityData.Challenges)
		{
			LineCrossChallengeData challengeData = GetChallengeData(challenge.ChallengeId);
			if (challengeData != null)
			{
				challengeData.Phrase(challenge);
				continue;
			}
			LineCrossChallengeData lineCrossChallengeData = new LineCrossChallengeData();
			lineCrossChallengeData.Phrase(challenge);
			ChallengeMap.Add(lineCrossChallengeData.GetId(), lineCrossChallengeData);
		}
	}

	public LineCrossChallengeData? GetChallengeData(int id)
	{
		ChallengeMap.TryGetValue(id, out LineCrossChallengeData value);
		return value;
	}

	public void OnChallengeDataUpdate(LineCrossChallengeData data)
	{
		LineCrossChallengeData challengeData = GetChallengeData(data.ChallengeId);
		if (challengeData != null)
		{
			challengeData.Phrase(data);
			return;
		}
		LineCrossChallengeData lineCrossChallengeData = new LineCrossChallengeData();
		lineCrossChallengeData.Phrase(data);
		ChallengeMap.Add(lineCrossChallengeData.GetId(), lineCrossChallengeData);
	}

	public int GetChallengeNumber()
	{
		return ChallengeMap.Count;
	}

	public int GetFinishChallengeNumber()
	{
		int num = 0;
		foreach (LineCrossChallengeData value in ChallengeMap.Values)
		{
			if (value.GetHasGetReward())
			{
				num++;
			}
		}
		return num;
	}

	public int GetGroupChallengeNumber(int groupId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LineCrossGroup value = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(groupId).Value;
		int num = 0;
		for (int i = 0; i < value.ChallengeListLength; i++)
		{
			int id = value.ChallengeList(i);
			if (GetChallengeData(id) != null)
			{
				num++;
			}
		}
		return num;
	}

	public int GetGroupRewardProgress(int groupId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LineCrossGroup value = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(groupId).Value;
		int num = 0;
		for (int i = 0; i < value.ChallengeListLength; i++)
		{
			int id = value.ChallengeList(i);
			LineCrossChallengeData challengeData = GetChallengeData(id);
			if (challengeData != null && challengeData.GetHasGetReward())
			{
				num++;
			}
		}
		return num;
	}

	public long GetGroupUnlockTime(int groupId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LineCrossGroup value = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(groupId).Value;
		long num = 0L;
		for (int i = 0; i < value.ChallengeListLength; i++)
		{
			int id = value.ChallengeList(i);
			LineCrossChallengeData challengeData = GetChallengeData(id);
			if (challengeData != null && challengeData.GetOpenTime() > num)
			{
				num = challengeData.GetOpenTime();
			}
		}
		return num;
	}

	public bool GetGroupHasGetReward(int groupId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LineCrossGroup value = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(groupId).Value;
		for (int i = 0; i < value.ChallengeListLength; i++)
		{
			int id = value.ChallengeList(i);
			LineCrossChallengeData challengeData = GetChallengeData(id);
			if (challengeData != null && !challengeData.GetHasGetReward())
			{
				return false;
			}
		}
		return true;
	}

	public bool GetIfHiddenGroup(int groupId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LineCrossGroup value = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(groupId).Value;
		return value.NeedFinishGroupLength > 0;
	}

	public bool GetChallengeRequireFinishState(int challengeId)
	{
		return GetChallengeData(challengeId)?.GetPreChallengeState() ?? false;
	}

	public bool IfGroupShow(int groupId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (GetIfHiddenGroup(groupId))
		{
			LineCrossGroup value = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(groupId).Value;
			for (int i = 0; i < value.NeedFinishGroupLength; i++)
			{
				int groupId2 = value.NeedFinishGroup(i);
				if (!GetGroupHasGetReward(groupId2))
				{
					return false;
				}
			}
		}
		return true;
	}

	public ELineCrossGroupState GetGroupState(int groupId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		LineCrossGroup value = LineCrossConfig.Instance.GetLineCrossGroupByGroupId(groupId).Value;
		bool flag = true;
		for (int i = 0; i < value.ChallengeListLength; i++)
		{
			int id = value.ChallengeList(i);
			LineCrossChallengeData challengeData = GetChallengeData(id);
			if (challengeData == null || !challengeData.GetHasGetReward())
			{
				flag = false;
				break;
			}
		}
		if (flag)
		{
			return ELineCrossGroupState.Passed;
		}
		if (!GetGroupIfOverUnlockTime(groupId))
		{
			return ELineCrossGroupState.Lock;
		}
		return ELineCrossGroupState.Normal;
	}

	public int[] GetShowGroupList()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		LineCrossEntrance value = LineCrossConfig.Instance.GetLineCrossEntranceById(Id).Value;
		List<int> list = new List<int>();
		for (int i = 0; i < value.GroupListLength; i++)
		{
			int num = value.GroupList(i);
			if (IfGroupShow(num))
			{
				list.Add(num);
			}
		}
		return list.ToArray();
	}

	public bool GetGroupIfOverUnlockTime(int groupId)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		long groupUnlockTime = GetGroupUnlockTime(groupId);
		return serverTime >= (double)groupUnlockTime;
	}

	public bool GetChallengeIfGetReward(int challengeId)
	{
		return GetChallengeData(challengeId)?.GetHasGetReward() ?? false;
	}

	private bool IfAllChallengeFinished()
	{
		foreach (LineCrossChallengeData value in ChallengeMap.Values)
		{
			if (!value.GetHasGetReward())
			{
				return false;
			}
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		return IfAllChallengeFinished();
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		foreach (LineCrossChallengeData value in ChallengeMap.Values)
		{
			if (LineCrossModel.Instance.GetChallengeRedDotState(value.GetId()))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckIfHaveChallenge(int challengeId)
	{
		return ChallengeMap.ContainsKey(challengeId);
	}
}
