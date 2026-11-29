using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IAlertSystemOption_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IAlertSystemOption_Union)typeId switch
		{
			IAlertSystemOption_Union.IAlertSystemOption => IAlertSystemOptionVerify.Verify(verifier, tablePos), 
			IAlertSystemOption_Union.IEnableAlertArea => IEnableAlertAreaVerify.Verify(verifier, tablePos), 
			IAlertSystemOption_Union.IModifyAlertValue => IModifyAlertValueVerify.Verify(verifier, tablePos), 
			IAlertSystemOption_Union.IEnableAlertUi => IEnableAlertUiVerify.Verify(verifier, tablePos), 
			IAlertSystemOption_Union.ISetAlertUiVisible => ISetAlertUiVisibleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
