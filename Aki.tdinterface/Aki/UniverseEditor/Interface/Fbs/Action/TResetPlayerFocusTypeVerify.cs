using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TResetPlayerFocusTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TResetPlayerFocusType)typeId switch
		{
			TResetPlayerFocusType.IResetPlayerFocusToDefaultDirection => IResetPlayerFocusToDefaultDirectionVerify.Verify(verifier, tablePos), 
			TResetPlayerFocusType.IResetPlayerFocusToFixedDirection => IResetPlayerFocusToFixedDirectionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
