using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public class SceneItemSplineMoveConfig : ISceneItemSplineMoveConfig
{
	public ISceneItemSplineMoveSegmentConfig? GlobalConfig { get; set; }

	public List<ISceneItemSplineMoveSegmentConfig>? PointConfigs { get; set; }

	public ISceneItemSplineMoveRange? SplineMoveRange { get; set; }

	public int MoveCount { get; set; }

	public bool IsClosedLoop { get; set; }

	public bool IsLookDir { get; set; }

	public bool EnableSplineMoveSmoothing { get; set; }

	public float ObjectLength { get; set; }
}
