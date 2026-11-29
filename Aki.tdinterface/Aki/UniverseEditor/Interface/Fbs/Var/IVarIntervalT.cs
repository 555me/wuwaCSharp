namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVarIntervalT
{
	public TVarRefUnion VarMin { get; set; }

	public TVarRefUnion VarMax { get; set; }

	public IVarIntervalT()
	{
		VarMin = null;
		VarMax = null;
	}
}
