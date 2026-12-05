namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public class BoxDesc : IBoxDesc
{
	public required Vector LocationOffset { get; set; }

	public required Vector HalfExtent { get; set; }
}
