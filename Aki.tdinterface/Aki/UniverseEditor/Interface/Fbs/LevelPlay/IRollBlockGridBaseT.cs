using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockGridBaseT
{
	public ERollBlockGridType Type { get; set; }

	public TRollBlockUnion Block { get; set; }

	public List<TRollBlockItemUnion> Items { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockGridBaseT()
	{
		Type = ERollBlockGridType.Empty;
		Block = null;
		Items = null;
		NullMask = 0;
	}
}
