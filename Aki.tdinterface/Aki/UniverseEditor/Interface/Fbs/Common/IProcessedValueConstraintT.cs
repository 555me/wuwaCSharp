namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IProcessedValueConstraintT
{
	public EProcessedValueType Type { get; set; }

	public TConstraintValueUnion Value { get; set; }

	public IProcessedValueConstraintT()
	{
		Type = EProcessedValueType.Constant;
		Value = null;
	}
}
