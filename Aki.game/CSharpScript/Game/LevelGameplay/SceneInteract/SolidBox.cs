namespace CSharpScript.Game.LevelGamePlay.SceneInteract;

internal class SolidBox : IBoxSnapshot
{
	public int RefCount;

	public readonly Vector Position = Vector.Create();

	public readonly Vector LocationOffset = Vector.Create();

	public readonly Vector WorldAabbMin = Vector.Create();

	public readonly Vector WorldAabbMax = Vector.Create();

	public Quat Rotation { get; } = Quat.Create(0.0, 0.0, 0.0, 1.0);

	public Vector HalfExtent { get; } = Vector.Create();

	public Vector WorldPosition { get; } = Vector.Create();
}
