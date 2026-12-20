using Aki.Game.LevelGamePlay.PathEffect;

namespace Aki.Game.LevelGamePlay.Common;

internal class PathEffectChasingState : StateBase<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState>
{
	public PathEffectChasingState(PathEffectTracker owner, PathEffectCommonDefine.EPathEffectTrackerState state, StateMachine<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(PathEffectCommonDefine.EPathEffectTrackerState? lastState)
	{
		base.Owner.OnChaseEnter();
	}

	protected override void OnUpdate(float delta)
	{
		if (base.Owner.StateTickChasing(delta))
		{
			base.StateMachine?.Switch(PathEffectCommonDefine.EPathEffectTrackerState.Following);
		}
	}

	protected override void OnExit(PathEffectCommonDefine.EPathEffectTrackerState nextState)
	{
		base.Owner.OnChaseExit();
	}
}
