using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IConditionT
{
	public TVarValueUnion Var1 { get; set; }

	public TVarValueUnion Var2 { get; set; }

	public string Compare { get; set; }

	public IConditionT()
	{
		Var1 = null;
		Var2 = null;
		Compare = null;
	}
}
