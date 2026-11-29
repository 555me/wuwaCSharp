namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IStabilityPointAttributeT
{
	public EPlayerAttributeType Type { get; set; }

	public ECompare Compare { get; set; }

	public int Value { get; set; }

	public int ValueGroup { get; set; }

	public byte NullMask { get; set; }

	public IStabilityPointAttributeT()
	{
		Type = EPlayerAttributeType.Health;
		Compare = ECompare.Eq;
		Value = 0;
		ValueGroup = 0;
		NullMask = 0;
	}
}
