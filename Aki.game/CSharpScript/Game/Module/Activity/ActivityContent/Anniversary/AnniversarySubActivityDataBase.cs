using System;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;

public abstract class AnniversarySubActivityDataBase
{
	protected int Id;

	protected int ActivityId;

	protected long UnlockTime;

	public long GetUnlockTime => UnlockTime;

	public AnniversarySubActivityDataBase(int id)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		Nullable anniversaryEntranceById = AnniversaryActivityConfig.Instance.GetAnniversaryEntranceById(id);
		if (anniversaryEntranceById.HasValue)
		{
			AnniversaryEntrance value = anniversaryEntranceById.Value;
			ActivityId = value.ActivityId;
		}
	}

	public EAnniversarySubId GetSubId()
	{
		return (EAnniversarySubId)Id;
	}

	public int GetActivityId()
	{
		return ActivityId;
	}

	public ActivityBaseData? GetActivityData()
	{
		return ActivityModel.Instance.GetActivityById(ActivityId);
	}

	public void SetUnlockTime(long unlockTime)
	{
		UnlockTime = unlockTime;
	}

	public EAnniversaryActivityState GetCurrentState()
	{
		ActivityBaseData activityData = GetActivityData();
		if (activityData == null)
		{
			return EAnniversaryActivityState.Lock;
		}
		if (activityData.CheckIfClose())
		{
			return EAnniversaryActivityState.Close;
		}
		if (activityData.FinishShowState)
		{
			return EAnniversaryActivityState.Finish;
		}
		return EAnniversaryActivityState.Unlock;
	}

	public virtual void FirstClickOpenView()
	{
		ActivityController.Instance.OpenActivityById(ActivityId);
	}

	public abstract (int, int) GetCurrentProgress();

	public bool NeedPlayUnlockSequence()
	{
		if (ActivityModel.Instance.GetActivityById(ActivityId) == null)
		{
			return false;
		}
		if (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)38) is ServerStorageSet serverStorageSet)
		{
			return !serverStorageSet.Has(ActivityId);
		}
		return true;
	}
}
