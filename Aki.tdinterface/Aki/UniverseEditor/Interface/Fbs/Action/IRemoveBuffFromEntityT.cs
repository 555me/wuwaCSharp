using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRemoveBuffFromEntityT
{
	public int EntityId { get; set; }

	public List<int> EntityIds { get; set; }

	public List<long> BuffIds { get; set; }

	public byte NullMask { get; set; }

	public IRemoveBuffFromEntityT()
	{
		EntityId = 0;
		EntityIds = null;
		BuffIds = null;
		NullMask = 0;
	}
}
