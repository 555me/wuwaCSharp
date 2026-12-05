namespace CSharpScript.Game.LevelGamePlay.SplineMoveTask;

public class SceneItemSplineMoveRangeByPointIndex : ISceneItemSplineMoveRangeByPointIndex, ISceneItemSplineMoveRange
{
	public ESceneItemSplineMoveRangeType Type { get; set; }

	public int StartIndex { get; set; }

	public int EndIndex { get; set; }
}
