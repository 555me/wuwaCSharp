using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IMotorParkourSystemVarT
{
	public EMotorParkourSystemVarType VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public IMotorParkourSystemVarT()
	{
		VarType = EMotorParkourSystemVarType.CurLap;
		VarRef = null;
	}
}
