using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IAddBuffToEntityT
{
	public int EntityId { get; set; }

	public List<int> EntityIds { get; set; }

	public List<long> BuffIds { get; set; }

	public List<long> PersistOnOfflineBuffIds { get; set; }

	public byte NullMask { get; set; }

	public IAddBuffToEntityT()
	{
		EntityId = 0;
		EntityIds = null;
		BuffIds = null;
		PersistOnOfflineBuffIds = null;
		NullMask = 0;
	}
}
