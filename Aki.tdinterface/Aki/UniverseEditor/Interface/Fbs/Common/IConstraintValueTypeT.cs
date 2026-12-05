namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IConstraintValueTypeT
{
	public EConstraintValueType Type { get; set; }

	public IConstraintValueTypeT()
	{
		Type = EConstraintValueType.Max;
	}
}
