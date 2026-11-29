using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockGridBreakTriggerT
{
	public ERollBlockGridType Type { get; set; }

	public TRollBlockUnion Block { get; set; }

	public List<TRollBlockItemUnion> Items { get; set; }

	public int Key { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockGridBreakTriggerT()
	{
		Type = ERollBlockGridType.Empty;
		Block = null;
		Items = null;
		Key = 0;
		NullMask = 0;
	}
}
