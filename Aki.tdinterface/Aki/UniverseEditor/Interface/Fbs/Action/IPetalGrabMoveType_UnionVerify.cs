using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IPetalGrabMoveType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPetalGrabMoveType_Union)typeId switch
		{
			IPetalGrabMoveType_Union.IPetalGrabMoveType => IPetalGrabMoveTypeVerify.Verify(verifier, tablePos), 
			IPetalGrabMoveType_Union.IPetalGrabMoveLinear => IPetalGrabMoveLinearVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
