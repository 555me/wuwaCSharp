namespace CSharpScript.Game.Module.MapRogue;

public class NodeConstructor : INodeConstructor
{
	public int GridId { get; set; }

	public IPos Position { get; set; }

	public int Cost { get; set; }

	public bool Walkable { get; set; }
}
