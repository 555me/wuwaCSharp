using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TLimitPlayOperationVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLimitPlayOperation)typeId switch
		{
			TLimitPlayOperation.ILimitPlayerAction => ILimitPlayerActionVerify.Verify(verifier, tablePos), 
			TLimitPlayOperation.ILimitPlayerBlockAll => ILimitPlayerBlockAllVerify.Verify(verifier, tablePos), 
			TLimitPlayOperation.ILimitPlayerCamera => ILimitPlayerCameraVerify.Verify(verifier, tablePos), 
			TLimitPlayOperation.ILimitPlayerMouse => ILimitPlayerMouseVerify.Verify(verifier, tablePos), 
			TLimitPlayOperation.ILimitPlayerMove => ILimitPlayerMoveVerify.Verify(verifier, tablePos), 
			TLimitPlayOperation.ILimitPlayerMoveNew => ILimitPlayerMoveNewVerify.Verify(verifier, tablePos), 
			TLimitPlayOperation.ILimitPlayerUI => ILimitPlayerUIVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
