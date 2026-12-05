namespace CSharpScript.Game.Module.CiacconaGal;

internal class CiacconaGalPlayerBeforeSubEndingState : BaseCiacconaGalPlayerState
{
	public CiacconaGalPlayerBeforeSubEndingState(CiacconaGalPlayer owner, ECiacconaGalPlayerState state, StateMachine<CiacconaGalPlayer, ECiacconaGalPlayerState>? stateMachine)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(ECiacconaGalPlayerState? lastState)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected Obj, but got Unknown
		base.OnEnter(lastState);
		float num = CiacconaGalUtils.GetAvgSubEndingDelayTime() * (float)TimeUtil.Instance.InverseMillisecond;
		TimerSystem.GameplayTimeInstance.Delay((TTimerAction)((float _) =>
		{
			((StateBase<CiacconaGalPlayer, ECiacconaGalPlayerState>)(object)this).Owner?.TrySwitchToState(ECiacconaGalPlayerState.SubEnding);
		}), num, (Stat)null, (string)null, true, 1f);
	}
}
