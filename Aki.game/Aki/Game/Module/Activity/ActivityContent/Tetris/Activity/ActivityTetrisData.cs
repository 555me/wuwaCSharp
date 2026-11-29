using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;

public class ActivityTetrisData : ActivityBaseData
{
	private readonly Dictionary<int, TetrisLevelInfo> ChallengeState = new Dictionary<int, TetrisLevelInfo>();

	protected override void PhraseEx(ActivityData data)
	{
		TetrisActivityInfo tetrisActivityInfo = data.TetrisActivityInfo;
		RepeatedField<TetrisLevelInfo> val = ((tetrisActivityInfo != null) ? tetrisActivityInfo.TetrisLevelInfos : null);
		if (val == null)
		{
			return;
		}
		foreach (TetrisLevelInfo item in val)
		{
			ChallengeState[item.Id] = item;
		}
	}

	public bool CheckChallengeComplete(int challengeId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Invalid comparison between Unknown and I4
		if (!ChallengeState.TryGetValue(challengeId, out TetrisLevelInfo value))
		{
			return false;
		}
		return (int)value.State == 2;
	}

	public bool CheckPreChallengeComplete(int challengeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Tetris levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(challengeId);
		if (levelConfig.UnlockId != 0)
		{
			return CheckChallengeComplete(levelConfig.UnlockId);
		}
		return true;
	}

	public bool CheckChallengeIsOpen(int challengeId)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (!ChallengeState.TryGetValue(challengeId, out TetrisLevelInfo value))
		{
			return false;
		}
		long unlockTime = value.UnlockTime;
		return serverTime >= (double)unlockTime;
	}

	public bool UpdateChallengeState(int challengeId, TetrisState state)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		if (!ChallengeState.TryGetValue(challengeId, out TetrisLevelInfo value))
		{
			return false;
		}
		value.State = state;
		EventSystem.Instance.Emit(EEventName.OnTetrisChallengeStateUpdate, challengeId);
		return true;
	}

	public bool CheckGroupRedPointShow(List<int> challengeIds)
	{
		foreach (int challengeId in challengeIds)
		{
			if (CheckChallengeRedPointShow(challengeId))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckChallengeRedPointShow(int challengeId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		int activityId = ActivityTetrisController.Instance.ActivityId;
		Tetris levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(challengeId);
		if (CheckChallengeComplete(challengeId))
		{
			return false;
		}
		if (!CheckChallengeIsOpen(challengeId))
		{
			return false;
		}
		if (levelConfig.UnlockId != 0 && !CheckChallengeComplete(levelConfig.UnlockId))
		{
			return false;
		}
		if (ActivityModel.Instance.GetActivityCacheData(activityId, 0, 10001, challengeId, 0) != 0)
		{
			return false;
		}
		return true;
	}

	public string GetUnlockDesc(int challengeId)
	{
		long unlockTime = ChallengeState[challengeId].UnlockTime;
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= (double)unlockTime)
		{
			return "";
		}
		string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat3((double)unlockTime - serverTime).CountDownText;
		if (countDownText == null)
		{
			return "";
		}
		return countDownText;
	}

	public int GetCompleteChallengeCount()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Invalid comparison between Unknown and I4
		int num = 0;
		foreach (TetrisLevelInfo value in ChallengeState.Values)
		{
			if ((int)value.State == 2)
			{
				num++;
			}
		}
		return num;
	}

	public int GetCurrentChallengeCount()
	{
		return ChallengeState.Count;
	}

	public int GetDisplayChallengeCount()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (int key in ChallengeState.Keys)
		{
			if (TetrisUtils.IsActivityEggLevel(ActivityTetrisConfig.Instance.GetLevelConfig(key)))
			{
				if (CheckPreChallengeComplete(key))
				{
					num++;
				}
			}
			else
			{
				num++;
			}
		}
		return num;
	}

	public int? GetChallengeRecord(int challengeId, int key)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if ((key < 0 || key > 6) ? true : false)
		{
			return null;
		}
		if (!ChallengeState.TryGetValue(challengeId, out TetrisLevelInfo value))
		{
			return null;
		}
		Tetris levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(challengeId);
		if (!levelConfig.NeedRecord)
		{
			return null;
		}
		return ((IReadOnlyDictionary<int, int>)value.Results).GetValueOrDefault(key, 0);
	}

	public bool UpdateLocalChallengeRecords(int challengeId, Dictionary<int, int> results)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		if (!ChallengeState.TryGetValue(challengeId, out TetrisLevelInfo value))
		{
			return false;
		}
		Tetris levelConfig = ActivityTetrisConfig.Instance.GetLevelConfig(challengeId);
		if (!levelConfig.NeedRecord)
		{
			return false;
		}
		bool result = false;
		int num = default;
		foreach (KeyValuePair<int, int> result2 in results)
		{
			if (value.Results.TryGetValue(result2.Key, ref num))
			{
				if (num < result2.Value)
				{
					value.Results[result2.Key] = result2.Value;
					result = true;
				}
			}
			else
			{
				value.Results.Add(result2.Key, result2.Value);
			}
		}
		return result;
	}

	protected override bool GetExDataFinishShowState()
	{
		return GetCompleteChallengeCount() == GetCurrentChallengeCount();
	}

	public override bool GetExDataRedPointShowState()
	{
		if (GetPreGuideQuestFinishState())
		{
			return ActivityTetrisController.Instance.GetRedPointShow();
		}
		return false;
	}
}
