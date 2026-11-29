using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TProcessedValueVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TProcessedValue)typeId switch
		{
			TProcessedValue.IProcessedValueConstant => IProcessedValueConstantVerify.Verify(verifier, tablePos), 
			TProcessedValue.IProcessedValueConstraint => IProcessedValueConstraintVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
