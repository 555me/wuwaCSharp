using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyActorMaterialT
{
	public List<IActorRefT> ActorRefs { get; set; }

	public TModifyActorMaterialTypeUnion Config { get; set; }

	public IModifyActorMaterialT()
	{
		ActorRefs = null;
		Config = null;
	}
}
