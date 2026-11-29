using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICommonCalculateVarT
{
	public TVarRefUnion Var1 { get; set; }

	public string Op { get; set; }

	public TVarRefUnion Var2 { get; set; }

	public TVarRefUnion Result { get; set; }

	public ICommonCalculateVarT()
	{
		Var1 = null;
		Op = null;
		Var2 = null;
		Result = null;
	}
}
