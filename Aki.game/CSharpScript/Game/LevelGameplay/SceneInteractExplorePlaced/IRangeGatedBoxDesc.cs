using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.SceneInteract;

namespace CSharpScript.Game.LevelGamePlay.SceneInteractExplorePlaced;

public interface IRangeGatedBoxDesc : IBoxDesc
{
	List<Vector> PointLocationOffsets { get; set; }

	int? LandingSplineEntityId { get; set; }
}
