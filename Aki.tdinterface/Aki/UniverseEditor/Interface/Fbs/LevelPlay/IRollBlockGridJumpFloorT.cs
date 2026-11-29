using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockGridJumpFloorT
{
	public ERollBlockGridType Type { get; set; }

	public TRollBlockUnion Block { get; set; }

	public List<TRollBlockItemUnion> Items { get; set; }

	public ERollBlockLayType JumpDirection { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockGridJumpFloorT()
	{
		Type = ERollBlockGridType.Empty;
		Block = null;
		Items = null;
		JumpDirection = ERollBlockLayType.Left;
		NullMask = 0;
	}
}
