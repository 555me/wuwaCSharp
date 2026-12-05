namespace CSharpScript.Game.NewWorld.SceneItem.Interface;

public class SceneItemGraphSelectResult : ISceneItemGraphSelectResult
{
	public int NodeId { get; set; }

	public required Vector Location { get; set; }
}
