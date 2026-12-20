using System;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolQuestRewardData
{
	private long ConditionHandleId;

	private int SavedProgress;

	private int? CachedTarget;

	public int QuestRewardId { get; }

	public int ConditionId { get; }

	public bool IsLocalCondition { get; }

	public bool Rewarded { get; private set; }

	public SolarSchoolQuestRewardData(int questRewardId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		QuestRewardId = questRewardId;
		Nullable questReward = SolarSchoolConfig.Instance.GetQuestReward(questRewardId);
		int num;
		SolarSchoolQuestReward valueOrDefault;
		if (!questReward.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = questReward.GetValueOrDefault();
			num = valueOrDefault.ConditionId;
		}
		ConditionId = num;
		int num2;
		if (!questReward.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault = questReward.GetValueOrDefault();
			num2 = (valueOrDefault.LocalCondition ? 1 : 0);
		}
		IsLocalCondition = (byte)num2 != 0;
	}

	public bool IsListening()
	{
		ActivityConditionBase condition;
		return TryGetRunningCondition(out condition);
	}

	public bool TryStartListening(Action onReached)
	{
		if (Rewarded || IsListening())
		{
			return false;
		}
		if (IsConditionReached())
		{
			onReached();
			return false;
		}
		return RegisterConditionListener(onReached);
	}

	public void StopListening()
	{
		if (ConditionHandleId == 0L)
		{
			return;
		}
		long conditionHandleId = ConditionHandleId;
		try
		{
			SaveRunningProgress();
		}
		finally
		{
			ActivityConditionCenter.Instance.Unregister(conditionHandleId);
			ConditionHandleId = 0L;
		}
	}

	public int GetProgress(out int target)
	{
		if (Rewarded || IsConditionReached())
		{
			target = GetTarget();
			return target;
		}
		if (TryGetRunningCondition(out ActivityConditionBase condition))
		{
			(int, int) tuple = ReadProgress(condition);
			target = tuple.Item2;
			return tuple.Item1;
		}
		target = GetTarget();
		if (!IsLocalCondition)
		{
			return 0;
		}
		return Math.Min(SavedProgress, target);
	}

	public int GetSaveProgress()
	{
		if (!IsLocalCondition)
		{
			return 0;
		}
		SaveRunningProgress();
		return SavedProgress;
	}

	public void MarkRewarded()
	{
		Rewarded = true;
	}

	public void Restore(bool rewarded, int progress)
	{
		Rewarded = rewarded;
		SavedProgress = progress;
	}

	public void ResetProgress()
	{
		StopListening();
		Rewarded = false;
		SavedProgress = 0;
	}

	private bool IsConditionReached()
	{
		if (ConditionId == 0)
		{
			return true;
		}
		return ActivityConditionCenter.Instance.CheckCondition(ConditionId, IsLocalCondition ? new Func<ActivityConditionBase, bool>(TryRestoreLocalProgress) : null);
	}

	private bool RegisterConditionListener(Action onReached)
	{
		long num = (IsLocalCondition ? ActivityConditionCenter.Instance.RegisterCondition(ConditionId, () =>
		{
			OnConditionReached(onReached);
		}, TryRestoreLocalProgress) : ActivityConditionCenter.Instance.RegisterCondition(ConditionId, () =>
		{
			OnConditionReached(onReached);
		}));
		if (num == 0L)
		{
			return false;
		}
		ConditionHandleId = num;
		if (ActivityConditionCenter.Instance.TryGetCondition(num, out ActivityConditionBase condition))
		{
			CachedTarget = ActivityConditionCenter.Instance.GetConditionTarget(condition);
		}
		return true;
	}

	private void OnConditionReached(Action onReached)
	{
		ConditionHandleId = 0L;
		onReached();
	}

	private bool TryGetRunningCondition(out ActivityConditionBase condition)
	{
		if (ConditionHandleId != 0L && ActivityConditionCenter.Instance.TryGetCondition(ConditionHandleId, out condition))
		{
			return true;
		}
		ConditionHandleId = 0L;
		condition = null;
		return false;
	}

	private (int Current, int Target) ReadProgress(ActivityConditionBase condition)
	{
		int conditionTarget = ActivityConditionCenter.Instance.GetConditionTarget(condition);
		CachedTarget = conditionTarget;
		return (Current: Math.Min(ActivityConditionCenter.Instance.GetConditionCurrent(condition), conditionTarget), Target: conditionTarget);
	}

	private bool TryRestoreLocalProgress(ActivityConditionBase condition)
	{
		if (condition is ISolarSchoolProgressCondition solarSchoolProgressCondition)
		{
			solarSchoolProgressCondition.RestoreProgress(SavedProgress);
			return true;
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("questRewardId", QuestRewardId);
		buffer[1] = ("conditionId", ConditionId);
		buffer[2] = ("conditionType", condition.GetType().Name);
		instance.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 任务奖励局部条件未实现进度接口", (ReadOnlySpan<(string, object)>)buffer);
		return false;
	}

	private int GetTarget()
	{
		if (CachedTarget.HasValue)
		{
			return CachedTarget.Value;
		}
		if (TryGetRunningCondition(out ActivityConditionBase condition))
		{
			CachedTarget = ActivityConditionCenter.Instance.GetConditionTarget(condition);
			return CachedTarget.Value;
		}
		if (ActivityConditionCenter.Instance.TryGetConditionTarget(ConditionId, out var target))
		{
			CachedTarget = target;
			return target;
		}
		return 0;
	}

	private void SaveRunningProgress()
	{
		if (IsLocalCondition && TryGetRunningCondition(out ActivityConditionBase condition))
		{
			SaveLocalProgress(condition);
		}
	}

	private void SaveLocalProgress(ActivityConditionBase condition)
	{
		if (condition is ISolarSchoolProgressCondition solarSchoolProgressCondition)
		{
			SavedProgress = solarSchoolProgressCondition.GetSaveProgress();
		}
	}
}
