namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IProcessedValueConstantT
{
	public EProcessedValueType Type { get; set; }

	public float Value { get; set; }

	public IProcessedValueConstantT()
	{
		Type = EProcessedValueType.Constant;
		Value = 0f;
	}
}
