using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class ILiftMoveType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (ILiftMoveType_Union)typeId switch
		{
			ILiftMoveType_Union.ILiftMoveType => ILiftMoveTypeVerify.Verify(verifier, tablePos), 
			ILiftMoveType_Union.ILiftMoveTypeDefault => ILiftMoveTypeDefaultVerify.Verify(verifier, tablePos), 
			ILiftMoveType_Union.ILiftMoveTypeTeleport => ILiftMoveTypeTeleportVerify.Verify(verifier, tablePos), 
			ILiftMoveType_Union.ILiftMoveTypeCustomSpeed => ILiftMoveTypeCustomSpeedVerify.Verify(verifier, tablePos), 
			ILiftMoveType_Union.ILiftMoveTypeCircular => ILiftMoveTypeCircularVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
