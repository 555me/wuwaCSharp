using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component;

public class NpcPerformMonsterNearbyState : NpcPerformBaseState
{
	private const int BUBBLE_TIME = 3;

	private readonly int PlayingMontageId;

	private bool HaveConfig;

	private IMontageId? MontageInfo;

	private float BubbleRate;

	private IBubbleIndex? FlowConfig;

	private ENpcPerformState? LastState;

	public NpcPerformMonsterNearbyState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	public override bool CanChangeFrom(ENpcPerformState fromState)
	{
		CommonNpcPerformComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		if (HaveConfig && fromState == ENpcPerformState.Idle)
		{
			return !component.IsInPlot;
		}
		return false;
	}

	protected override void OnCreate(IEntityArgs? args = null)
	{
		base.OnCreate(args);
		NpcPerformComponent p = args.GetP1<NpcPerformComponent>();
		if (((p != null) ? p.NpcMonsterClosePerform : null) == null)
		{
			HaveConfig = false;
			return;
		}
		HaveConfig = true;
		MontageInfo = p.NpcMonsterClosePerform.Montage;
		BubbleRate = p.NpcMonsterClosePerform.BubbleRate;
		FlowConfig = p.NpcMonsterClosePerform.Bubble;
	}

	protected override void OnEnter(ENpcPerformState? lastState)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected Obj, but got Unknown
		LastState = lastState;
		CommonNpcPerformComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		if (component != null && component.HasBrain)
		{
			((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<BaseMoveComponent>()?.StopMove(isStop: false);
		}
		string montagePath = component?.GetMontagePath(MontageInfo);
		PlayMontage(new IPlayMontageParam
		{
			MontagePath = montagePath,
			IsLoop = true
		});
		if (PlayingMontageId < 0)
		{
			TimerSystem.Instance.Delay((TTimerAction)((float delta) =>
			{
				((StateBase<EntityHandle, ENpcPerformState>)(object)this).StateMachine.Switch(LastState.Value);
			}), 3000f, (Stat)null, (string)null, true, 1f);
		}
		NpcPerceptionReactionUtil.ShowHeadDialog((Entity)(object)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, BubbleRate, FlowConfig);
	}

	protected override void OnExit(ENpcPerformState nextState)
	{
		StopMontage(new IStopMontageParam
		{
			Method = EStopMethod.BlendOut
		});
	}

	protected override void OnDestroy()
	{
	}
}
