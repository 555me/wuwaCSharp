using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IResetPlayerFocusType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IResetPlayerFocusType_Union)typeId switch
		{
			IResetPlayerFocusType_Union.IResetPlayerFocusType => IResetPlayerFocusTypeVerify.Verify(verifier, tablePos), 
			IResetPlayerFocusType_Union.IResetPlayerFocusToDefaultDirection => IResetPlayerFocusToDefaultDirectionVerify.Verify(verifier, tablePos), 
			IResetPlayerFocusType_Union.IResetPlayerFocusToFixedDirection => IResetPlayerFocusToFixedDirectionVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
