using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICompareVarInChildQuestT
{
	public TVarRefUnion Var1 { get; set; }

	public ECompare Compare { get; set; }

	public TVarRefUnion Var2 { get; set; }

	public ICompareVarInChildQuestT()
	{
		Var1 = null;
		Compare = ECompare.Eq;
		Var2 = null;
	}
}
