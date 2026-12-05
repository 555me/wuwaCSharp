namespace CSharpScript.Game.Guide.GroupInfo;

public class PendingState : StateBase<GuideGroupInfo, EGuideGroupState>
{
	private TimerHandle? CheckTimer;

	public PendingState(GuideGroupInfo owner, EGuideGroupState state, StateMachine<GuideGroupInfo, EGuideGroupState>? stateMachine = null)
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

	protected override void OnEnter(EGuideGroupState? lastState)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Expected Obj, but got Unknown
		ClearTimer();
		CheckTimer = TimerSystem.GameplayTimeInstance.Forever((TTimerAction)((float _) =>
		{
			if (base.Owner.CanEnterExecuting())
			{
				ClearTimer();
				base.Owner.StateMachine.Switch(EGuideGroupState.Executing);
			}
		}), 1000f, 1f, (Stat)null, (string)null, true);
	}

	protected override void OnExit(EGuideGroupState nextState)
	{
		ClearTimer();
	}
}
