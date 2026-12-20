using Aki.Game.LevelGamePlay.PathEffect;

namespace Aki.Game.LevelGamePlay.Common;

internal class PathEffectFollowingState : StateBase<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState>
{
	public PathEffectFollowingState(PathEffectTracker owner, PathEffectCommonDefine.EPathEffectTrackerState state, StateMachine<PathEffectTracker, PathEffectCommonDefine.EPathEffectTrackerState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnUpdate(float delta)
	{
		base.Owner.StateTickFollowing();
	}
}
