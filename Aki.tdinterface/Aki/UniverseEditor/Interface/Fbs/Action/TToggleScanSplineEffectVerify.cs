using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class TToggleScanSplineEffectVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TToggleScanSplineEffect)typeId switch
		{
			TToggleScanSplineEffect.ICloseTraceSpline => ICloseTraceSplineVerify.Verify(verifier, tablePos), 
			TToggleScanSplineEffect.IOpenTraceSpline => IOpenTraceSplineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
