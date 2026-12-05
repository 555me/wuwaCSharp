using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFlipperSystemVarT
{
	public EFlipperSystemVar VarType { get; set; }

	public TVarRefUnion VarRef { get; set; }

	public IFlipperSystemVarT()
	{
		VarType = EFlipperSystemVar.LifeRemain;
		VarRef = null;
	}
}
