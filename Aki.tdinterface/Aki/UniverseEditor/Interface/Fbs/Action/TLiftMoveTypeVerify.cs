using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TLiftMoveTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TLiftMoveType)typeId switch
		{
			TLiftMoveType.ILiftMoveTypeCircular => ILiftMoveTypeCircularVerify.Verify(verifier, tablePos), 
			TLiftMoveType.ILiftMoveTypeCustomSpeed => ILiftMoveTypeCustomSpeedVerify.Verify(verifier, tablePos), 
			TLiftMoveType.ILiftMoveTypeDefault => ILiftMoveTypeDefaultVerify.Verify(verifier, tablePos), 
			TLiftMoveType.ILiftMoveTypeTeleport => ILiftMoveTypeTeleportVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
