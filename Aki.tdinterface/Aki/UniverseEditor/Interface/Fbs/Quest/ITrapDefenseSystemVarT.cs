using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITrapDefenseSystemVarT
{
	public ETrapDefenseSystemVarType VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public ITrapDefenseSystemVarT()
	{
		VarType = ETrapDefenseSystemVarType.Health;
		VarRef = null;
	}
}
