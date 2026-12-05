using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class IWaySplinePointType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IWaySplinePointType_Union)typeId switch
		{
			IWaySplinePointType_Union.IWaySplinePointType => IWaySplinePointTypeVerify.Verify(verifier, tablePos), 
			IWaySplinePointType_Union.IWaySplineCommonPoint => IWaySplineCommonPointVerify.Verify(verifier, tablePos), 
			IWaySplinePointType_Union.IWaySplineStartPoint => IWaySplineStartPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
