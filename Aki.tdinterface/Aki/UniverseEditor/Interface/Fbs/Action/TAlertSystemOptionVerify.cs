using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TAlertSystemOptionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TAlertSystemOption)typeId switch
		{
			TAlertSystemOption.IEnableAlertArea => IEnableAlertAreaVerify.Verify(verifier, tablePos), 
			TAlertSystemOption.IEnableAlertUi => IEnableAlertUiVerify.Verify(verifier, tablePos), 
			TAlertSystemOption.IModifyAlertValue => IModifyAlertValueVerify.Verify(verifier, tablePos), 
			TAlertSystemOption.ISetAlertUiVisible => ISetAlertUiVisibleVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
