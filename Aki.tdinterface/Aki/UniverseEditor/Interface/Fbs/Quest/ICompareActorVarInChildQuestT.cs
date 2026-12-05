using Aki.UniverseEditor.Interface.Fbs.Actor;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICompareActorVarInChildQuestT
{
	public IActorRefT ActorRef { get; set; }

	public string Var1 { get; set; }

	public ECompare Compare { get; set; }

	public TVarRefUnion Var2 { get; set; }

	public ICompareActorVarInChildQuestT()
	{
		ActorRef = null;
		Var1 = null;
		Compare = ECompare.Eq;
		Var2 = null;
	}
}
