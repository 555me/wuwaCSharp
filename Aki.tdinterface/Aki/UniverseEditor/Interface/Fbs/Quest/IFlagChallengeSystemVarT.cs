using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFlagChallengeSystemVarT
{
	public EFlagChallengeSystemVarType VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public IFlagChallengeSystemVarT()
	{
		VarType = EFlagChallengeSystemVarType.IsCompleted;
		VarRef = null;
	}
}
