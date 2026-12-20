namespace Aki.Game.LevelGamePlay.SceneInteract;

public interface IBoxSnapshot
{
	Vector WorldPosition { get; }

	Quat Rotation { get; }

	Vector HalfExtent { get; }
}
