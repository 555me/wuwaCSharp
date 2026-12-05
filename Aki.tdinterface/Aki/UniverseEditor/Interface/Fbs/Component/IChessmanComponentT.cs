using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IChessmanComponentT
{
	public bool Disabled { get; set; }

	public List<IActionInfoT> StartMovingActions { get; set; }

	public List<IActionInfoT> EndMovingActions { get; set; }

	public byte NullMask { get; set; }

	public IChessmanComponentT()
	{
		Disabled = false;
		StartMovingActions = null;
		EndMovingActions = null;
		NullMask = 0;
	}
}
