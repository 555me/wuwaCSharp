public class NpcPerformBaseState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null) : StateBase<EntityHandle, ENpcPerformState>(owner, state, stateMachine)
{
	protected CreatureDataComponent? CreatureDataComp;

	protected BaseCharacterComponent? ActorComp;

	protected BaseAnimationComponent? AnimComp;

	protected CommonNpcPerformComponent? PerformComp;

	protected int ConfigId;

	protected bool InteractRequestWaiting;

	protected Transform TmpTrans = Transform.Create();

	protected Vector TmpVector = Vector.Create();

	protected PawnTurnActionController? TurnActionController => PerformComp?.TurnActionController;

	protected override void OnCreate(IEntityArgs? config = null)
	{
		CreatureDataComp = ((Entity)base.Owner.Entity).GetComponent<CreatureDataComponent>();
		ActorComp = ((Entity)base.Owner.Entity).GetComponent<BaseCharacterComponent>();
		PerformComp = ((Entity)base.Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		ConfigId = CreatureDataComp.GetPbDataId();
		AnimComp = ((Entity)base.Owner.Entity).GetComponent<BaseAnimationComponent>();
	}

	public virtual void OnPlayerInteractTurnActionStart()
	{
	}

	public virtual void OnPlayerInteractTurnActionEnd()
	{
	}

	public void PlayMontage(IPlayMontageParam param)
	{
		PerformComp.PlayPerformMontage(EPerformMode.Ecology, param);
	}

	public void StopMontage(IStopMontageParam param)
	{
		PerformComp.StopPerformMontage(EPerformMode.Ecology, param);
	}
}
