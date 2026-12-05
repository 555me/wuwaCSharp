using Aki.Protocol;

public interface IBuffModifierData
{
	EAttributeType AttributeId { get; }

	float[] Value1 { get; }

	float[] Value2 { get; }

	int[] CalculationPolicy { get; }
}
