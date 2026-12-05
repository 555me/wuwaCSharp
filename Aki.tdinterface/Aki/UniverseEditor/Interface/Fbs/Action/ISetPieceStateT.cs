using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetPieceStateT
{
	public ESetJigsawFoundationType Type { get; set; }

	public int EntityId { get; set; }

	public List<IJigsawPieceT> PieceState { get; set; }

	public ISetPieceStateT()
	{
		Type = ESetJigsawFoundationType.SetPieceState;
		EntityId = 0;
		PieceState = null;
	}
}
