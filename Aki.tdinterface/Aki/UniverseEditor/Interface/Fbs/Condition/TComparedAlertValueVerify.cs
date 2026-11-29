using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TComparedAlertValueVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TComparedAlertValue)typeId switch
		{
			TComparedAlertValue.ICompareCustomAlertValue => ICompareCustomAlertValueVerify.Verify(verifier, tablePos), 
			TComparedAlertValue.ICompareMaxAlertValue => ICompareMaxAlertValueVerify.Verify(verifier, tablePos), 
			TComparedAlertValue.ICompareMinAlertValue => ICompareMinAlertValueVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
