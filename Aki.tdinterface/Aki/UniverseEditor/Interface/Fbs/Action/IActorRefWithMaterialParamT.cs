using Aki.UniverseEditor.Interface.Fbs.Actor;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IActorRefWithMaterialParamT
{
	public IActorRefT ActorRef { get; set; }

	public string MaterialParam { get; set; }

	public IActorRefWithMaterialParamT()
	{
		ActorRef = null;
		MaterialParam = null;
	}
}
