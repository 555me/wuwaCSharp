using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IProcessedValueType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IProcessedValueType_Union)typeId switch
		{
			IProcessedValueType_Union.IProcessedValueType => IProcessedValueTypeVerify.Verify(verifier, tablePos), 
			IProcessedValueType_Union.IProcessedValueConstant => IProcessedValueConstantVerify.Verify(verifier, tablePos), 
			IProcessedValueType_Union.IProcessedValueConstraint => IProcessedValueConstraintVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
