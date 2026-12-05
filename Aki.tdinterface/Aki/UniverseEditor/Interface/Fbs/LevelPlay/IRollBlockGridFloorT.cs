using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockGridFloorT
{
	public ERollBlockGridType Type { get; set; }

	public TRollBlockUnion Block { get; set; }

	public List<TRollBlockItemUnion> Items { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockGridFloorT()
	{
		Type = ERollBlockGridType.Empty;
		Block = null;
		Items = null;
		NullMask = 0;
	}
}
