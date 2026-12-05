using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.SceneInteract;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractExplorePlaced;

public class RangeGatedBoxDesc : IRangeGatedBoxDesc, IBoxDesc
{
	public required Vector LocationOffset { get; set; }

	public required Vector HalfExtent { get; set; }

	public required List<Vector> PointLocationOffsets { get; set; }

	public int? LandingSplineEntityId { get; set; }
}
