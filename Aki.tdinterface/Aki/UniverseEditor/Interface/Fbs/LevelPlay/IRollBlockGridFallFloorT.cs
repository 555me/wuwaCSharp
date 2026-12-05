using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockGridFallFloorT
{
	public ERollBlockGridType Type { get; set; }

	public TRollBlockUnion Block { get; set; }

	public List<TRollBlockItemUnion> Items { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockGridFallFloorT()
	{
		Type = ERollBlockGridType.Empty;
		Block = null;
		Items = null;
		NullMask = 0;
	}
}
