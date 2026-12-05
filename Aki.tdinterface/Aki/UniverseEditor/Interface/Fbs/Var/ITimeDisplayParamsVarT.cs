namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ITimeDisplayParamsVarT
{
	public ETimeDisplayDataSource Type { get; set; }

	public TVarRefUnion Var { get; set; }

	public ITimeDisplayParamsVarT()
	{
		Type = ETimeDisplayDataSource.Constant;
		Var = null;
	}
}
