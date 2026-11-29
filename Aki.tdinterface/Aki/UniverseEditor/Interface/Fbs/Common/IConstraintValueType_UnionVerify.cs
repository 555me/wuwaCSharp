using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IConstraintValueType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IConstraintValueType_Union)typeId switch
		{
			IConstraintValueType_Union.IConstraintValueType => IConstraintValueTypeVerify.Verify(verifier, tablePos), 
			IConstraintValueType_Union.IConstraintValueMax => IConstraintValueMaxVerify.Verify(verifier, tablePos), 
			IConstraintValueType_Union.IConstraintValueMin => IConstraintValueMinVerify.Verify(verifier, tablePos), 
			IConstraintValueType_Union.IConstraintValueClamp => IConstraintValueClampVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
