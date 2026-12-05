using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public static class TWaySplinePointTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TWaySplinePointType)typeId switch
		{
			TWaySplinePointType.IWaySplineCommonPoint => IWaySplineCommonPointVerify.Verify(verifier, tablePos), 
			TWaySplinePointType.IWaySplineStartPoint => IWaySplineStartPointVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
