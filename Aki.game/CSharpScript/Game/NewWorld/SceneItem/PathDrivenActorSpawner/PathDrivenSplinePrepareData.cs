using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.SplineMoveTask;

namespace CSharpScript.Game.NewWorld.SceneItem.PathDrivenActorSpawner;

public class PathDrivenSplinePrepareData : IPathDrivenSplinePrepareData
{
	public int SplineEntityId { get; set; }

	public ISceneItemSplineMoveConfig SplineMoveConfig { get; set; }

	public List<string> CurvePaths { get; set; }
}
