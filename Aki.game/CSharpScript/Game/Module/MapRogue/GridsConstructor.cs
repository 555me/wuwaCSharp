using System.Collections.Generic;

namespace CSharpScript.Game.Module.MapRogue;

public class GridsConstructor : IGridsConstructor
{
	public List<IPathNode> Matrix { get; set; }

	public int Width { get; set; }

	public int Height { get; set; }
}
