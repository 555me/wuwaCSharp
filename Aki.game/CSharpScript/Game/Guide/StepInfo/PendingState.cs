namespace CSharpScript.Game.Guide.StepInfo;

internal class PendingState : StateBase<GuideStepInfo, EGuideStepState>
{
	private TimerHandle? CheckTimer;

	public PendingState(GuideStepInfo owner, EGuideStepState state, StateMachine<GuideStepInfo, EGuideStepState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	private void ClearTimer()
	{
		if (CheckTimer != null)
		{
			TimerSystem.GameplayTimeInstance.Remove(CheckTimer);
			CheckTimer = null;
		}
	}

	protected override void OnEnter(EGuideStepState? lastState)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		ClearTimer();
		CheckTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			if (base.Owner.CanEnterExecuting())
			{
				ClearTimer();
				base.Owner.SwitchState(EGuideStepState.Executing);
			}
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnExit(EGuideStepState nextState)
	{
		base.Owner.StopLockInput();
		ClearTimer();
	}
}
