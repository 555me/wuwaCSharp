using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IChessmanPickInteractionT
{
	public EPickInteraction Type { get; set; }

	public List<IActionInfoT> CheckedActions { get; set; }

	public List<IActionInfoT> UncheckedActions { get; set; }

	public int TargetChessboard { get; set; }

	public string AvailablePosEffect { get; set; }

	public byte NullMask { get; set; }

	public IChessmanPickInteractionT()
	{
		Type = EPickInteraction.ChessmanInteract;
		CheckedActions = null;
		UncheckedActions = null;
		TargetChessboard = 0;
		AvailablePosEffect = null;
		NullMask = 0;
	}
}
