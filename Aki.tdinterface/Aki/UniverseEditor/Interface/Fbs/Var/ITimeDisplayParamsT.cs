namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ITimeDisplayParamsT
{
	public ETimeDisplayDataSource Type { get; set; }

	public ITimeDisplayParamsT()
	{
		Type = ETimeDisplayDataSource.Constant;
	}
}
