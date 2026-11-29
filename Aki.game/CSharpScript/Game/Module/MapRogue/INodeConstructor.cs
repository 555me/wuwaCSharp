namespace CSharpScript.Game.Module.MapRogue;

public interface INodeConstructor
{
	int GridId { get; set; }

	IPos Position { get; set; }

	int Cost { get; set; }

	bool Walkable { get; set; }
}
