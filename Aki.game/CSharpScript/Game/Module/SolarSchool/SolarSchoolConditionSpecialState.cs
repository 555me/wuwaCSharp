using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolConditionSpecialState : ActivityConditionBase, ISolarSchoolProgressCondition
{
	private int BehaviorId;

	private ESolarSchoolSpecialState ExpectedState;

	private bool UseLocalProgress;

	private bool LocalReached;

	protected override bool CanListenInternal => true;

	protected override bool OnInitialize(ConditionParams p)
	{
		BehaviorId = p.GetInt("BehaviorId");
		ExpectedState = p.GetEnum<ESolarSchoolSpecialState>("State");
		return true;
	}

	protected override bool OnCheck()
	{
		if (!UseLocalProgress)
		{
			return IsRawReached();
		}
		return LocalReached;
	}

	protected override void OnAddEventListener()
	{
		EventSystem.Instance.Add<int>(EEventName.SolarSchoolSpecialStateChanged, OnSpecialStateChanged);
	}

	protected override void OnRemoveEventListener()
	{
		EventSystem.Instance.Remove<int>(EEventName.SolarSchoolSpecialStateChanged, OnSpecialStateChanged);
	}

	protected override void OnClear()
	{
		BehaviorId = 0;
		ExpectedState = ESolarSchoolSpecialState.None;
		UseLocalProgress = false;
		LocalReached = false;
	}

	public void RestoreProgress(int progress)
	{
		UseLocalProgress = true;
		LocalReached = progress > 0;
	}

	public int GetSaveProgress()
	{
		if (!UseLocalProgress || !LocalReached)
		{
			return 0;
		}
		return 1;
	}

	private bool IsRawReached()
	{
		return SolarSchoolGamePlayModel.Instance.PlayerData.GetSpecialState(BehaviorId) == ExpectedState;
	}

	private void OnSpecialStateChanged(int behaviorId)
	{
		if (behaviorId == BehaviorId)
		{
			if (UseLocalProgress)
			{
				LocalReached |= IsRawReached();
			}
			FinishExecute();
		}
	}
}
