using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetVarT
{
	public TVarRefUnion VarLeft { get; set; }

	public TVarRefUnion VarRight { get; set; }

	public ISetVarT()
	{
		VarLeft = null;
		VarRight = null;
	}
}
