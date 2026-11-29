using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISystemOptionT
{
	public int OptionId { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public byte NullMask { get; set; }

	public ISystemOptionT()
	{
		OptionId = 0;
		Actions = null;
		NullMask = 0;
	}
}
