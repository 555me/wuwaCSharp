namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IProcessedValueTypeT
{
	public EProcessedValueType Type { get; set; }

	public IProcessedValueTypeT()
	{
		Type = EProcessedValueType.Constant;
	}
}
