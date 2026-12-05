namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ITimeDisplayParamsConstantT
{
	public ETimeDisplayDataSource Type { get; set; }

	public int Value { get; set; }

	public ITimeDisplayParamsConstantT()
	{
		Type = ETimeDisplayDataSource.Constant;
		Value = 0;
	}
}
