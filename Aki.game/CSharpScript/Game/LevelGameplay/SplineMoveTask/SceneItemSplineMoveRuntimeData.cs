namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public class SceneItemSplineMoveRuntimeData : ISceneItemSplineMoveRuntimeData
{
	public float? DistanceAloneSpline { get; set; }

	public Vector? CurPos { get; set; }

	public Rotator? CurRot { get; set; }
}
