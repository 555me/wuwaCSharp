namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public interface ISceneItemSplineMoveRangeByDistAlongSpline : ISceneItemSplineMoveRange
{
	float StartDis { get; set; }

	float EndDis { get; set; }
}
