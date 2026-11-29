using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IComparedAlertValueType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IComparedAlertValueType_Union)typeId switch
		{
			IComparedAlertValueType_Union.IComparedAlertValueType => IComparedAlertValueTypeVerify.Verify(verifier, tablePos), 
			IComparedAlertValueType_Union.ICompareMinAlertValue => ICompareMinAlertValueVerify.Verify(verifier, tablePos), 
			IComparedAlertValueType_Union.ICompareMaxAlertValue => ICompareMaxAlertValueVerify.Verify(verifier, tablePos), 
			IComparedAlertValueType_Union.ICompareCustomAlertValue => ICompareCustomAlertValueVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
