using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRandomInteractT
{
	public int RandomCount { get; set; }

	public List<IRandomInteractOptionT> Options { get; set; }

	public IRandomInteractT()
	{
		RandomCount = 0;
		Options = null;
	}
}
