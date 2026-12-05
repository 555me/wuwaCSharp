using Aki.UniverseEditor.Interface.Fbs.Actor;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetActorVarT
{
	public IActorRefT ActorRef { get; set; }

	public string VarLeft { get; set; }

	public TVarRefUnion VarRight { get; set; }

	public ISetActorVarT()
	{
		ActorRef = null;
		VarLeft = null;
		VarRight = null;
	}
}
