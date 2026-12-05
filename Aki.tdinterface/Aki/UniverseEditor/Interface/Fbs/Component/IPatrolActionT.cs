using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IPatrolActionT
{
	public int Point { get; set; }

	public List<IActionInfoT> Actions { get; set; }

	public IPatrolActionT()
	{
		Point = 0;
		Actions = null;
	}
}
