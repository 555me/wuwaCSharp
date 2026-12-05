using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.FixProcessor;

public class ILevelPlayFixProcessorT
{
	public List<IFixActionT> FixActions { get; set; }

	public ILevelPlayFixProcessorT()
	{
		FixActions = null;
	}
}
