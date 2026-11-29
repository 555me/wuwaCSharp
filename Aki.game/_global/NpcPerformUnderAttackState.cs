using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;
using CSharpScript.Game.Common.Event;

public class NpcPerformUnderAttackState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null) : NpcPerformBaseState(owner, state, stateMachine)
{
	private const int BUBBLE_TIME = 3;

	private bool HaveUnderAttackConfig;

	private int BubbleRate;

	private IBubbleIndex? FlowConfig;

	private readonly Vector DefaultDirect = Vector.Create();

	private ENpcPerformState? LastState;

	public override bool CanChangeFrom(ENpcPerformState fromState)
	{
		CommonNpcPerformComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		if (HaveUnderAttackConfig && fromState == ENpcPerformState.Idle)
		{
			return !component.IsInPlot;
		}
		return false;
	}

	public void SetDefaultDirect(Vector direct)
	{
		DefaultDirect.DeepCopy(direct);
	}

	protected override void OnCreate(IEntityArgs? args = null)
	{
		base.OnCreate(args);
		NpcPerformComponent p = args.GetP1<NpcPerformComponent>();
		if (((p != null) ? p.NpcHitShow : null) == null)
		{
			HaveUnderAttackConfig = false;
			return;
		}
		HaveUnderAttackConfig = true;
		BubbleRate = p.NpcHitShow.BubbleRate;
		FlowConfig = p.NpcHitShow.HitBubble;
	}

	protected override void OnEnter(ENpcPerformState? lastState)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected Obj, but got Unknown
		LastState = lastState;
		CommonNpcPerformComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		if (component != null && component.HasBrain)
		{
			((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<BaseMoveComponent>()?.StopMove(isStop: false);
		}
		if (component != null && component.IsMontagePlaying())
		{
			component.StopPerformMontage(EPerformMode.Ecology, new IStopMontageParam
			{
				Method = EStopMethod.BlendOut,
				BlendOutTime = 0f
			});
		}
		if (!HaveUnderAttackConfig)
		{
			TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
			{
				((StateBase<EntityHandle, ENpcPerformState>)(object)this).StateMachine.Switch(LastState.Value);
			}), 3000f, (Stat)null, (string)null, true, 1f);
		}
		NpcPerceptionReactionUtil.ShowHeadDialog((Entity)(object)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, BubbleRate, FlowConfig);
		EventSystem.Instance.EmitWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner, EEventName.OnNpcBeenAttackedStart);
	}

	protected override void OnExit(ENpcPerformState nextState)
	{
		EventSystem.Instance.EmitWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner, EEventName.OnNpcBeenAttackedEnd);
	}

	protected override void OnDestroy()
	{
	}
}
