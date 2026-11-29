using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IControlPointEventConfigT
{
	public int Index { get; set; }

	public List<IActionInfoT> LeftInEventActions { get; set; }

	public List<IActionInfoT> LeftOutEventActions { get; set; }

	public List<IActionInfoT> RightInEventActions { get; set; }

	public List<IActionInfoT> RightOutEventActions { get; set; }

	public byte NullMask { get; set; }

	public IControlPointEventConfigT()
	{
		Index = 0;
		LeftInEventActions = null;
		LeftOutEventActions = null;
		RightInEventActions = null;
		RightOutEventActions = null;
		NullMask = 0;
	}
}
