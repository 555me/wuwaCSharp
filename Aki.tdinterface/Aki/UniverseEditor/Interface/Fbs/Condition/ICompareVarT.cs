using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICompareVarT
{
	public EVisibleCondition Type { get; set; }

	public ECompare Compare { get; set; }

	public TVarRefUnion Var1 { get; set; }

	public TVarRefUnion Var2 { get; set; }

	public ICompareVarT()
	{
		Type = EVisibleCondition.Weather;
		Compare = ECompare.Eq;
		Var1 = null;
		Var2 = null;
	}
}
