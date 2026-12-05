using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IEventRotatorT
{
	public List<IActionInfoT> StartActions { get; set; }

	public List<IActionInfoT> EndActions { get; set; }

	public IEventRotatorT()
	{
		StartActions = null;
		EndActions = null;
	}
}
