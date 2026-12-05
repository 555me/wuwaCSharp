using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRoleTowerSystemVarT
{
	public ERoleTowerSystemVarType VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public IRoleTowerSystemVarT()
	{
		VarType = ERoleTowerSystemVarType.Batch;
		VarRef = null;
	}
}
