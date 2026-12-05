namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public class SceneItemSplineMoveRangeByDistAlongSpline : ISceneItemSplineMoveRangeByDistAlongSpline, ISceneItemSplineMoveRange
{
	public ESceneItemSplineMoveRangeType Type { get; set; }

	public float StartDis { get; set; }

	public float EndDis { get; set; }
}
