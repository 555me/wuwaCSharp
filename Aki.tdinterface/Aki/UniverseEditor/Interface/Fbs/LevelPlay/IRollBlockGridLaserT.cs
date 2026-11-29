using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public class IRollBlockGridLaserT
{
	public ERollBlockGridType Type { get; set; }

	public TRollBlockUnion Block { get; set; }

	public List<TRollBlockItemUnion> Items { get; set; }

	public ERollBlockLayType Direction { get; set; }

	public int Length { get; set; }

	public int Height { get; set; }

	public byte NullMask { get; set; }

	public IRollBlockGridLaserT()
	{
		Type = ERollBlockGridType.Empty;
		Block = null;
		Items = null;
		Direction = ERollBlockLayType.Left;
		Length = 0;
		Height = 0;
		NullMask = 0;
	}
}
