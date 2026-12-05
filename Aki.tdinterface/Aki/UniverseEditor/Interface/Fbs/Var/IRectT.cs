namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IRectT
{
	public IVector2T Min { get; set; }

	public IVector2T Max { get; set; }

	public IRectT()
	{
		Min = null;
		Max = null;
	}
}
