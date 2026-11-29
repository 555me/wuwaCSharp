using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IRogueTowerTrialSystemVarT
{
	public ERogueTowerTrialSystemVarType VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public IRogueTowerTrialSystemVarT()
	{
		VarType = ERogueTowerTrialSystemVarType.KillBoss1;
		VarRef = null;
	}
}
