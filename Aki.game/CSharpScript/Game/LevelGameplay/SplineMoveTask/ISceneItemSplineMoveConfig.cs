using System.Collections.Generic;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public interface ISceneItemSplineMoveConfig
{
	ISceneItemSplineMoveSegmentConfig? GlobalConfig { get; set; }

	List<ISceneItemSplineMoveSegmentConfig>? PointConfigs { get; set; }

	ISceneItemSplineMoveRange? SplineMoveRange { get; set; }

	int MoveCount { get; set; }

	bool IsClosedLoop { get; set; }

	bool IsLookDir { get; set; }

	bool EnableSplineMoveSmoothing { get; set; }

	float ObjectLength { get; set; }
}
