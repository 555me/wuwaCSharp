using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IToggleAirWallT
{
	public TToggleAirWallUnion Option { get; set; }

	public List<IActorRefT> ActorRefs { get; set; }

	public IToggleAirWallT()
	{
		Option = null;
		ActorRefs = null;
	}
}
