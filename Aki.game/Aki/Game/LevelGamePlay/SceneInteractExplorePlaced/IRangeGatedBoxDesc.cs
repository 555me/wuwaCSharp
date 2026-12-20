using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteract;

namespace Aki.Game.LevelGamePlay.SceneInteractExplorePlaced;

public interface IRangeGatedBoxDesc : IBoxDesc
{
	List<Vector> PointLocationOffsets { get; set; }

	int? LandingSplineEntityId { get; set; }
}
