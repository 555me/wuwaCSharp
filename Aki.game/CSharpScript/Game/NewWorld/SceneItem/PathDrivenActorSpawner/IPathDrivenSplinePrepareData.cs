using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.SplineMoveTask;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public interface IPathDrivenSplinePrepareData
{
	int SplineEntityId { get; set; }

	ISceneItemSplineMoveConfig SplineMoveConfig { get; set; }

	List<string> CurvePaths { get; set; }
}
