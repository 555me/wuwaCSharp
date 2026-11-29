namespace CSharpScript.Game.Module.MapRogue;

public interface IPathNode
{
	int GridIndex { get; }

	int Cost { get; }

	bool Walkable { get; }
}
