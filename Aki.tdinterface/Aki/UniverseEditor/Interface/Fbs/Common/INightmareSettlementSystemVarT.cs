using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class INightmareSettlementSystemVarT
{
	public ENightmareSettlementSystemVarType VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public INightmareSettlementSystemVarT()
	{
		VarType = ENightmareSettlementSystemVarType.MonsterKilled;
		VarRef = null;
	}
}
