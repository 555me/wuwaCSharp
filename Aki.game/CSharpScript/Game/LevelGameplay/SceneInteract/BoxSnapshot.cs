namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

public class BoxSnapshot : IBoxSnapshot
{
	public required Vector WorldPosition { get; set; }

	public required Quat Rotation { get; set; }

	public required Vector HalfExtent { get; set; }
}
