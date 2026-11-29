using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IActiveRenjuPieceT
{
	public EJigsawCompleteCondition Type { get; set; }

	public List<IRenjuConfigT> RenjuConfig { get; set; }

	public List<IJigsawItemMatchedConfigT> ExitMatchedConfig { get; set; }

	public byte NullMask { get; set; }

	public IActiveRenjuPieceT()
	{
		Type = EJigsawCompleteCondition.ActivateAllCorrectPiece;
		RenjuConfig = null;
		ExitMatchedConfig = null;
		NullMask = 0;
	}
}
