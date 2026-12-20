using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;

namespace Aki.Game.LevelGamePlay.SceneInteractExplorePlaced;

public class RangeGatedBoxDesc : IRangeGatedBoxDesc, IBoxDesc
{
	public required Vector LocationOffset { get; set; }

	public required Vector HalfExtent { get; set; }

	public required List<Vector> PointLocationOffsets { get; set; }

	public int? LandingSplineEntityId { get; set; }
}
