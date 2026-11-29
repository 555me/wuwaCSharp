namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IConstraintValueClampT
{
	public EConstraintValueType Type { get; set; }

	public float MinValue { get; set; }

	public float MaxValue { get; set; }

	public IConstraintValueClampT()
	{
		Type = EConstraintValueType.Max;
		MinValue = 0f;
		MaxValue = 0f;
	}
}
