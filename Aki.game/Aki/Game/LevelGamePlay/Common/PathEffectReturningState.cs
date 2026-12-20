using Aki.Game.LevelGamePlay.PathEffect;

namespace Aki.Game.LevelGamePlay.Common;

internal class PathEffectReturningState : StateBase<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState>
{
	public PathEffectReturningState(PathEffectTracker owner, PathEffectCommonDefine.EPathEffectTrackerState state, StateMachine<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnUpdate(float delta)
	{
		if (base.Owner.StateTickReturning(delta))
		{
			base.StateMachine?.Switch(PathEffectCommonDefine.EPathEffectTrackerState.Suspended);
		}
	}

	protected override void OnExit(PathEffectCommonDefine.EPathEffectTrackerState nextState)
	{
		base.Owner.OnReturnExit();
	}
}
