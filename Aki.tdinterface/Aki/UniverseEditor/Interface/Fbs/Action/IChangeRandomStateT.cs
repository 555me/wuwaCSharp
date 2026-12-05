using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeRandomStateT
{
	public List<int> StateIds { get; set; }

	public IChangeRandomStateT()
	{
		StateIds = null;
	}
}
