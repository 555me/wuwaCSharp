namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IConstraintValueMinT
{
	public EConstraintValueType Type { get; set; }

	public float MinValue { get; set; }

	public IConstraintValueMinT()
	{
		Type = EConstraintValueType.Max;
		MinValue = 0f;
	}
}
