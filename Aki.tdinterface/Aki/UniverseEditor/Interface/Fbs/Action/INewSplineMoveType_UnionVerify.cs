using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class INewSplineMoveType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (INewSplineMoveType_Union)typeId switch
		{
			INewSplineMoveType_Union.INewSplineMoveType => INewSplineMoveTypeVerify.Verify(verifier, tablePos), 
			INewSplineMoveType_Union.IFrontAxleTrackingSplineMove => IFrontAxleTrackingSplineMoveVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
