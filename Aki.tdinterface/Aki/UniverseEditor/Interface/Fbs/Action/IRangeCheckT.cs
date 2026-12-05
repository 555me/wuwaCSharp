namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IRangeCheckT
{
	public ERangeCheckType Type { get; set; }

	public IRangeCheckT()
	{
		Type = ERangeCheckType.Cone;
	}
}
