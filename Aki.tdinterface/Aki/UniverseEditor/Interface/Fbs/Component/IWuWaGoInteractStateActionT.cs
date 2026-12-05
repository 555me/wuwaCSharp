using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IWuWaGoInteractStateActionT
{
	public string EntityState { get; set; }

	public List<IActionInfoT> ActionList { get; set; }

	public IWuWaGoInteractStateActionT()
	{
		EntityState = null;
		ActionList = null;
	}
}
