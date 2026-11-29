using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISequenceFrameEventT
{
	public string EventKey { get; set; }

	public List<IActionInfoT> EventActions { get; set; }

	public ISequenceFrameEventT()
	{
		EventKey = null;
		EventActions = null;
	}
}
