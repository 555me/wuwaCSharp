using Aki.Game.LevelGamePlay.PathEffect;

namespace Aki.Game.LevelGamePlay.Common;

internal class PathEffectSuspendedState : StateBase<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState>
{
	public PathEffectSuspendedState(PathEffectTracker owner, PathEffectCommonDefine.EPathEffectTrackerState state, StateMachine<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(PathEffectCommonDefine.EPathEffectTrackerState? lastState)
	{
		base.Owner.OnSuspendedEnter();
	}

	protected override void OnUpdate(float delta)
	{
		if (base.Owner.IsPlayerInResumeRadius())
		{
			base.StateMachine?.Switch(PathEffectCommonDefine.EPathEffectTrackerState.Chasing);
		}
	}
}
