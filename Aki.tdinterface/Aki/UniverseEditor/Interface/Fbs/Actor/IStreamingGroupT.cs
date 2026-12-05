using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Actor;

public class IStreamingGroupT
{
	public int EntityId { get; set; }

	public List<IActorRefT> RefData { get; set; }

	public IStreamingGroupT()
	{
		EntityId = 0;
		RefData = null;
	}
}
