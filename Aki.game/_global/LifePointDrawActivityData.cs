using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class LifePointDrawActivityData : ActivityBaseData
{
	private Dictionary<int, LifePointChallengeDataInstance> ChallengeMap = new Dictionary<int, LifePointChallengeDataInstance>();

	protected override void PhraseEx(ActivityData data)
	{
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		LifePointChallengeActivityData lifePointChallenge = data.LifePointChallenge;
		if (lifePointChallenge == null)
		{
			return;
		}
		foreach (LifePointChallengeData challenge in lifePointChallenge.Challenges)
		{
			LifePointChallengeDataInstance challengeData = GetChallengeData(challenge.ChallengeId);
			if (challengeData != null)
			{
				challengeData.Phrase(challenge);
				continue;
			}
			LifePointChallengeDataInstance lifePointChallengeDataInstance = new LifePointChallengeDataInstance();
			lifePointChallengeDataInstance.Phrase(challenge);
			ChallengeMap[lifePointChallengeDataInstance.GetId()] = lifePointChallengeDataInstance;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			LifePointEntrance value = LifePointDrawConfig.Instance.GetLifePointEntranceById(Id).Value;
			if (num2 < value.GroupListLength)
			{
				value = LifePointDrawConfig.Instance.GetLifePointEntranceById(Id).Value;
				int p = value.GroupList(num);
				EventSystem.Instance.Emit(EEventName.RefreshLifePointDrawGroupRedDot, p);
				num++;
				continue;
			}
			break;
		}
	}

	public LifePointChallengeDataInstance GetChallengeData(int id)
	{
		ChallengeMap.TryGetValue(id, out LifePointChallengeDataInstance value);
		return value;
	}

	public void OnLifePointChallengeDataUpdate(LifePointChallengeData data)
	{
		LifePointChallengeDataInstance challengeData = GetChallengeData(data.ChallengeId);
		if (challengeData != null)
		{
			challengeData.Phrase(data);
			return;
		}
		LifePointChallengeDataInstance lifePointChallengeDataInstance = new LifePointChallengeDataInstance();
		lifePointChallengeDataInstance.Phrase(data);
		ChallengeMap[lifePointChallengeDataInstance.GetId()] = lifePointChallengeDataInstance;
	}

	public int GetChallengeNumber()
	{
		return ChallengeMap.Count;
	}

	public int GetFinishChallengeNumber()
	{
		int num = 0;
		foreach (LifePointChallengeDataInstance value in ChallengeMap.Values)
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
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			LifePointGroup value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
			if (num3 >= value.ChallengeListLength)
			{
				break;
			}
			value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
			int id = value.ChallengeList(num2);
			if (GetChallengeData(id) != null)
			{
				num++;
			}
			num2++;
		}
		return num;
	}

	public long GetGroupUnlockTime(int groupId)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		long num = 0L;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			LifePointGroup value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
			if (num3 >= value.ChallengeListLength)
			{
				break;
			}
			value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
			int id = value.ChallengeList(num2);
			LifePointChallengeDataInstance challengeData = GetChallengeData(id);
			if (challengeData != null && challengeData.GetOpenTime() > num)
			{
				num = challengeData.GetOpenTime();
			}
			num2++;
		}
		return num;
	}

	public bool GetGroupIfOverUnlockTime(int groupId)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		long groupUnlockTime = GetGroupUnlockTime(groupId);
		return serverTime >= (double)groupUnlockTime;
	}

	public bool GetGroupHasGetReward(int groupId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		while (true)
		{
			int num2 = num;
			LifePointGroup value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
			if (num2 >= value.ChallengeListLength)
			{
				break;
			}
			value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
			int id = value.ChallengeList(num);
			LifePointChallengeDataInstance challengeData = GetChallengeData(id);
			if (challengeData != null && !challengeData.GetHasGetReward())
			{
				return false;
			}
			num++;
		}
		return true;
	}

	public int GetGroupRewardProgress(int groupId)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			LifePointGroup value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
			if (num3 >= value.ChallengeListLength)
			{
				break;
			}
			value = LifePointDrawConfig.Instance.GetLifePointGroupByGroupId(groupId).Value;
			int id = value.ChallengeList(num2);
			LifePointChallengeDataInstance challengeData = GetChallengeData(id);
			if (challengeData != null && challengeData.GetHasGetReward())
			{
				num++;
			}
			num2++;
		}
		return num;
	}

	public bool GetChallengeIfGetReward(int challengeId)
	{
		return GetChallengeData(challengeId)?.GetHasGetReward() ?? false;
	}

	public bool GetChallengeRequireFinishState(int challengeId)
	{
		return GetChallengeData(challengeId)?.GetPreChallengeState() ?? false;
	}

	public bool CheckIfHaveChallenge(int challengeId)
	{
		return ChallengeMap.ContainsKey(challengeId);
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		foreach (LifePointChallengeDataInstance value in ChallengeMap.Values)
		{
			if (LifePointDrawModel.Instance.GetChallengeRedDotState(value.GetId()))
			{
				return true;
			}
		}
		return false;
	}
}
