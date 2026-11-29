namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IConstraintValueMaxT
{
	public EConstraintValueType Type { get; set; }

	public float MaxValue { get; set; }

	public IConstraintValueMaxT()
	{
		Type = EConstraintValueType.Max;
		MaxValue = 0f;
	}
}
