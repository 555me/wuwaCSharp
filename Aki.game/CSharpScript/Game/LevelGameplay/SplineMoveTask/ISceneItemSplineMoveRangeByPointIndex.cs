namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public interface ISceneItemSplineMoveRangeByPointIndex : ISceneItemSplineMoveRange
{
	int StartIndex { get; set; }

	int EndIndex { get; set; }
}
