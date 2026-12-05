using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public class IFixProcessorT
{
	public List<IFixActionT> FixActions { get; set; }

	public IFixProcessorT()
	{
		FixActions = null;
	}
}
