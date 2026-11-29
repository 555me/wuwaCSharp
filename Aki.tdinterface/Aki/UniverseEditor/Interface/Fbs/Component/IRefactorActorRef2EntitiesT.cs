using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefactorActorRef2EntitiesT
{
	public List<IActorRefT> Actors { get; set; }

	public List<int> EntityIds { get; set; }

	public IRefactorActorRef2EntitiesT()
	{
		Actors = null;
		EntityIds = null;
	}
}
