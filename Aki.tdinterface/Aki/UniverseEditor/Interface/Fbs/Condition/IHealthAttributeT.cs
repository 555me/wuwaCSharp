namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IHealthAttributeT
{
	public EPlayerAttributeType Type { get; set; }

	public ECompare Compare { get; set; }

	public float Value { get; set; }

	public IHealthAttributeT()
	{
		Type = EPlayerAttributeType.Health;
		Compare = ECompare.Eq;
		Value = 0f;
	}
}
