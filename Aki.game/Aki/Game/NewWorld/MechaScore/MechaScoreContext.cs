using System;

namespace Aki.Game.NewWorld.MechaScore;

internal sealed class MechaScoreContext
{
	public Action<MechaScoreRule> EndContinuousPerform;

	public Func<bool> IsRunning;

	public EntityHandle? OwnerEntityHandle;

	public Action<MechaScoreRule> ReportHit;
}
