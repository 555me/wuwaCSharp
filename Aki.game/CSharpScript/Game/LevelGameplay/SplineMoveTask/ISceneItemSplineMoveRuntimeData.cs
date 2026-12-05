namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public interface ISceneItemSplineMoveRuntimeData
{
	float? DistanceAloneSpline { get; set; }

	Vector? CurPos { get; set; }

	Rotator? CurRot { get; set; }
}
