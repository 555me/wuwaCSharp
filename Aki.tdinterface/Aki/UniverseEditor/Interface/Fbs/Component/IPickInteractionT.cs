using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPickInteractionT
{
	public EPickInteraction Type { get; set; }

	public List<IActionInfoT> CheckedActions { get; set; }

	public List<IActionInfoT> UncheckedActions { get; set; }

	public byte NullMask { get; set; }

	public IPickInteractionT()
	{
		Type = EPickInteraction.ChessmanInteract;
		CheckedActions = null;
		UncheckedActions = null;
		NullMask = 0;
	}
}
