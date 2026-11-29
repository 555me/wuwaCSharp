using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IGradingSystemVarT
{
	public EGradingSystemVarType VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public IGradingSystemVarT()
	{
		VarType = EGradingSystemVarType.Score;
		VarRef = null;
	}
}
