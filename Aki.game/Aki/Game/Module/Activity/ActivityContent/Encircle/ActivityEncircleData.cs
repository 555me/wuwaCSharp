using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace Aki.Game.Module.Activity.ActivityContent.Encircle;

public class ActivityEncircleData : ActivityBaseData
{
	private readonly Dictionary<int, EncircleChallengePb> ChallengeState = new Dictionary<int, EncircleChallengePb>();

	private readonly Dictionary<int, bool> UnlockNewChallenge = new Dictionary<int, bool>();

	protected override void PhraseEx(ActivityData data)
	{
		EncircleActivityPb encircleActivityPb = data.EncircleActivityPb;
		RepeatedField<EncircleChallengePb> val = ((encircleActivityPb != null) ? encircleActivityPb.Challenges : null);
		if (val == null)
		{
			return;
		}
		foreach (EncircleChallengePb item in val)
		{
			ChallengeState[item.ChallengeId] = item;
		}
	}

	public bool CheckChallengeNewUnlock(int challengeId)
	{
		bool value;
		return UnlockNewChallenge.TryGetValue(challengeId, out value) & value;
	}

	public void MarkChallengeNewUnlock(int challengeId, bool value = false)
	{
		UnlockNewChallenge[challengeId] = value;
	}

	public bool CheckChallengeComplete(int challengeId)
	{
		if (ChallengeState.TryGetValue(challengeId, out EncircleChallengePb value))
		{
			return value.Pass;
		}
		return false;
	}

	public bool CheckPreChallengeComplete(int challengeId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EncircleChallenge value = ActivityEncircleConfig.Instance.GetEncircleChallengeConfig(challengeId).Value;
		if (value.PreId != 0)
		{
			return CheckChallengeComplete(value.PreId);
		}
		return true;
	}

	public int GetCompleteChallengeCount()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ActivityEncircleController.Instance.ActivityId;
		IReadOnlyList<EncircleChallengeGroup> encircleGroups = ActivityEncircleConfig.Instance.GetEncircleGroups(activityId);
		if (encircleGroups == null)
		{
			return 0;
		}
		int num = 0;
		foreach (EncircleChallengeGroup item in encircleGroups)
		{
			EncircleChallengeGroup current = item;
			if (CheckChallengeComplete(current.Challenges(0)))
			{
				num++;
			}
			if (CheckChallengeComplete(current.Challenges(1)))
			{
				num++;
			}
		}
		return num;
	}

	public int GetCurrentChallengeCount()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ActivityEncircleController.Instance.ActivityId;
		IReadOnlyList<EncircleChallengeGroup> encircleGroups = ActivityEncircleConfig.Instance.GetEncircleGroups(activityId);
		if (encircleGroups == null)
		{
			return 0;
		}
		int num = 0;
		foreach (EncircleChallengeGroup item in encircleGroups)
		{
			EncircleChallengeGroup current = item;
			num += current.ChallengesLength;
		}
		return num;
	}

	public int GetCurrentChallenge()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ActivityEncircleController.Instance.ActivityId;
		IReadOnlyList<EncircleChallengeGroup> encircleGroups = ActivityEncircleConfig.Instance.GetEncircleGroups(activityId);
		if (encircleGroups == null)
		{
			return 0;
		}
		foreach (EncircleChallengeGroup item in encircleGroups)
		{
			EncircleChallengeGroup current = item;
			foreach (int item2 in current.ChallengesIter())
			{
				if (!CheckChallengeComplete(item2))
				{
					return item2;
				}
			}
		}
		return 0;
	}

	public int GetCurrentGroup()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ActivityEncircleController.Instance.ActivityId;
		IReadOnlyList<EncircleChallengeGroup> encircleGroups = ActivityEncircleConfig.Instance.GetEncircleGroups(activityId);
		if (encircleGroups == null)
		{
			return 0;
		}
		foreach (EncircleChallengeGroup item in encircleGroups)
		{
			EncircleChallengeGroup current = item;
			if (!CheckChallengeComplete(current.Challenges(0)))
			{
				return current.Id;
			}
		}
		return encircleGroups.Count;
	}

	public int GetChallengeRecord(int challengeId)
	{
		if (!ChallengeState.TryGetValue(challengeId, out EncircleChallengePb value))
		{
			return 0;
		}
		return value.MinStep;
	}

	public void UpdateChallengeInfo(EncircleChallengePb challengeInfo)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (!(UnlockNewChallenge.TryGetValue(challengeInfo.ChallengeId, out var value) & value) && !CheckChallengeComplete(challengeInfo.ChallengeId))
		{
			EncircleChallenge value2 = ActivityEncircleConfig.Instance.GetEncircleChallengeConfig(challengeInfo.ChallengeId).Value;
			if (value2.Difficulty == 0)
			{
				UnlockNewChallenge[challengeInfo.ChallengeId] = true;
			}
		}
		ChallengeState[challengeInfo.ChallengeId] = challengeInfo;
		EventSystem.Instance.Emit<EncircleChallengePb>(EEventName.EncircleDataUpdate, challengeInfo);
	}

	public bool CheckChallengeIsOpen(int challengeId)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (!ChallengeState.TryGetValue(challengeId, out EncircleChallengePb value))
		{
			return false;
		}
		long openTime = value.OpenTime;
		return serverTime >= (double)openTime;
	}

	public string GetUnlockDesc(int challengeId)
	{
		long openTime = ChallengeState[challengeId].OpenTime;
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= (double)openTime)
		{
			return "";
		}
		string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat3((double)openTime - serverTime).CountDownText;
		if (countDownText == null)
		{
			return "";
		}
		return countDownText;
	}

	public bool CheckGroupRedPointShow(int groupId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		EncircleChallengeGroup value = ActivityEncircleConfig.Instance.GetEncircleGroup(groupId).Value;
		if (!CheckChallengeRedPointShow(value.Challenges(0)))
		{
			return CheckChallengeRedPointShow(value.Challenges(1));
		}
		return true;
	}

	public bool CheckChallengeRedPointShow(int challengeId)
	{
		int activityId = ActivityEncircleController.Instance.ActivityId;
		if (CheckChallengeComplete(challengeId))
		{
			return false;
		}
		if (!CheckChallengeIsOpen(challengeId))
		{
			return false;
		}
		if (!CheckPreChallengeComplete(challengeId))
		{
			return false;
		}
		if (ActivityModel.Instance.GetActivityCacheData(activityId, 0, 10001, challengeId, 0) != 0)
		{
			return false;
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		return GetCompleteChallengeCount() == GetCurrentChallengeCount();
	}

	public override bool GetExDataRedPointShowState()
	{
		return ActivityEncircleController.Instance.GetRedPointShow();
	}
}
