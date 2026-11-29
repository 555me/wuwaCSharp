using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IMotorFightSystemVarT
{
	public EMotorFightSystemVar VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public IMotorFightSystemVarT()
	{
		VarType = EMotorFightSystemVar.LevelProgress;
		VarRef = null;
	}
}
