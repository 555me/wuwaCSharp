using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IActivateSpecifiedPieceT
{
	public EJigsawCompleteCondition Type { get; set; }

	public List<IActivateSpecifiedPieceConfigT> Config { get; set; }

	public IActivateSpecifiedPieceT()
	{
		Type = EJigsawCompleteCondition.ActivateAllCorrectPiece;
		Config = null;
	}
}
