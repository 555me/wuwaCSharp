using System;

namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public class SceneItemSplineMoveSegmentConstantTimeConfig : ISceneItemSplineMoveSegmentConfig
{
	public float Time;

	public string? TimeDisCurve;

	[Obsolete]
	public ESceneItemSplineMoveSegmentConfigType Type => ESceneItemSplineMoveSegmentConfigType.ConstantTime;

	public float? WaitTime { get; set; }
}
