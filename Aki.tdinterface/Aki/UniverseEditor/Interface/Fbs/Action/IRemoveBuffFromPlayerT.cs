using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemoveBuffFromPlayerT
{
	public List<long> BuffIds { get; set; }

	public IRemoveBuffFromPlayerT()
	{
		BuffIds = null;
	}
}
