using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareVarConditionT
{
	public ECondition Type { get; set; }

	public TVarRefUnion Var1 { get; set; }

	public ECompare Compare { get; set; }

	public TVarRefUnion Var2 { get; set; }

	public ICompareVarConditionT()
	{
		Type = ECondition.CompareVar;
		Var1 = null;
		Compare = ECompare.Eq;
		Var2 = null;
	}
}
