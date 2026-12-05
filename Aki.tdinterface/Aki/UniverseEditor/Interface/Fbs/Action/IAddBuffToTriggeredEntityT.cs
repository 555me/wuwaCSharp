using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddBuffToTriggeredEntityT
{
	public List<long> BuffIds { get; set; }

	public IAddBuffToTriggeredEntityT()
	{
		BuffIds = null;
	}
}
