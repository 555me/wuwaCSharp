using System;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public interface ISceneItemSplineMoveSegmentConfig
{
	[Obsolete]
	ESceneItemSplineMoveSegmentConfigType Type { get; }

	float? WaitTime { get; set; }
}
