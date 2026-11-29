using System;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public class SceneItemSplineMoveSegmentConstantSpeedConfig : ISceneItemSplineMoveSegmentConfig
{
	public float Speed;

	[Obsolete]
	public ESceneItemSplineMoveSegmentConfigType Type => ESceneItemSplineMoveSegmentConfigType.ConstantSpeed;

	public float? WaitTime { get; set; }
}
