using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemoveBuffToTriggeredEntityT
{
	public List<long> BuffIds { get; set; }

	public IRemoveBuffToTriggeredEntityT()
	{
		BuffIds = null;
	}
}
