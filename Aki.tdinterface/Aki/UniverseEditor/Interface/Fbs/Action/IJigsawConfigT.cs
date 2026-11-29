using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IJigsawConfigT
{
	public int Row { get; set; }

	public int Column { get; set; }

	public int Size { get; set; }

	public EJigsawShape Shape { get; set; }

	public List<IJigsawPieceT> Pieces { get; set; }

	public byte NullMask { get; set; }

	public IJigsawConfigT()
	{
		Row = 0;
		Column = 0;
		Size = 0;
		Shape = EJigsawShape.Circle;
		Pieces = null;
		NullMask = 0;
	}
}
