using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IFindSunSpiritGridConfigT
{
	public List<TFindSunSpiritGridUnion> Grids { get; set; }

	public IVector2T BoardSize { get; set; }

	public IFindSunSpiritGridConfigT()
	{
		Grids = null;
		BoardSize = null;
	}
}
