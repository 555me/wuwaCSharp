using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ISetPieceState_SetValue
{
	public ESetJigsawFoundationType Type;

	public int EntityId;

	public List<IJigsawPiece> PieceState;
}
