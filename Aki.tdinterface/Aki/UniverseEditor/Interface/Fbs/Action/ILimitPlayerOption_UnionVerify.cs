using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ILimitPlayerOption_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILimitPlayerOption_Union)typeId switch
		{
			ILimitPlayerOption_Union.ILimitPlayerOption => ILimitPlayerOptionVerify.Verify(verifier, tablePos), 
			ILimitPlayerOption_Union.ILimitPlayerMove => ILimitPlayerMoveVerify.Verify(verifier, tablePos), 
			ILimitPlayerOption_Union.ILimitPlayerAction => ILimitPlayerActionVerify.Verify(verifier, tablePos), 
			ILimitPlayerOption_Union.ILimitPlayerCamera => ILimitPlayerCameraVerify.Verify(verifier, tablePos), 
			ILimitPlayerOption_Union.ILimitPlayerMouse => ILimitPlayerMouseVerify.Verify(verifier, tablePos), 
			ILimitPlayerOption_Union.ILimitPlayerMoveNew => ILimitPlayerMoveNewVerify.Verify(verifier, tablePos), 
			ILimitPlayerOption_Union.ILimitPlayerUI => ILimitPlayerUIVerify.Verify(verifier, tablePos), 
			ILimitPlayerOption_Union.ILimitPlayerBlockAll => ILimitPlayerBlockAllVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
