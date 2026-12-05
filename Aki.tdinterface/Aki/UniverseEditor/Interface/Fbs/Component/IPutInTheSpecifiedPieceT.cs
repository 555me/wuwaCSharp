using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPutInTheSpecifiedPieceT
{
	public EJigsawCompleteCondition Type { get; set; }

	public List<IJigsawPieceMatchT> MatchList { get; set; }

	public IPutInTheSpecifiedPieceT()
	{
		Type = EJigsawCompleteCondition.ActivateAllCorrectPiece;
		MatchList = null;
	}
}
