using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockGridLinkGoalT
{
	public ERollBlockGridType Type { get; set; }

	public TRollBlockUnion Block { get; set; }

	public List<TRollBlockItemUnion> Items { get; set; }

	public ERollBlockLayType LinkDirection { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockGridLinkGoalT()
	{
		Type = ERollBlockGridType.Empty;
		Block = null;
		Items = null;
		LinkDirection = ERollBlockLayType.Left;
		NullMask = 0;
	}
}
