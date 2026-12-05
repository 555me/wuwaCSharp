using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IKurotatoSystemVarT
{
	public EKurotatoSystemVarType VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public IKurotatoSystemVarT()
	{
		VarType = EKurotatoSystemVarType.Gold;
		VarRef = null;
	}
}
