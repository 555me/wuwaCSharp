using System.Collections.Generic;

namespace CSharpScript.Game.Module.MapRogue;

public interface IGridsConstructor
{
	List<IPathNode> Matrix { get; set; }

	int Width { get; set; }

	int Height { get; set; }
}
