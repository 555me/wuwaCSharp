using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISurvivorsRougeSystemVarT
{
	public ESurvivorsRougeSystemVarType VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public ISurvivorsRougeSystemVarT()
	{
		VarType = ESurvivorsRougeSystemVarType.Gold;
		VarRef = null;
	}
}
