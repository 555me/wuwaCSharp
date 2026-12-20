using System.Collections.Generic;

namespace Aki.Game.NewWorld.MechaScore;

internal sealed class MechaScoreSession
{
	public readonly Dictionary<int, int> AccumulatedScoreByScoreId = new Dictionary<int, int>();

	public readonly IReadOnlyList<MechaScoreConfigCache> ConfigCaches;

	public readonly MechaScoreContext Context;

	public readonly IReadOnlyList<IMechaScoreDetector> Detectors;

	public readonly MultiplierBinder MultiplierBinder;

	public readonly MechaScoreMultiplierTracker MultiplierTracker;

	public readonly int OwningNodeId;

	public readonly long OwningTreeIncId;

	public readonly int OwningTreeOwnerId;

	public readonly MechaScoreReporter Reporter;

	public int LocalEstimatedTotal;

	public MechaScoreSession(long owningTreeIncId, int owningNodeId, int owningTreeOwnerId, IReadOnlyList<MechaScoreConfigCache> configCaches, MechaScoreMultiplierTracker multiplierTracker, MechaScoreContext context, IReadOnlyList<IMechaScoreDetector> detectors, MultiplierBinder multiplierBinder)
	{
		OwningTreeIncId = owningTreeIncId;
		OwningNodeId = owningNodeId;
		OwningTreeOwnerId = owningTreeOwnerId;
		ConfigCaches = configCaches;
		MultiplierTracker = multiplierTracker;
		Context = context;
		Detectors = detectors;
		MultiplierBinder = multiplierBinder;
		Reporter = new MechaScoreReporter(owningTreeIncId, owningNodeId, owningTreeOwnerId, () => LocalEstimatedTotal);
	}
}
