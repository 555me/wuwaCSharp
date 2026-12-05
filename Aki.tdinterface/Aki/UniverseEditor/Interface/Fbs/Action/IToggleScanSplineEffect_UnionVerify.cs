using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public static class IToggleScanSplineEffect_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IToggleScanSplineEffect_Union)typeId switch
		{
			IToggleScanSplineEffect_Union.IToggleScanSplineEffect => IToggleScanSplineEffectVerify.Verify(verifier, tablePos), 
			IToggleScanSplineEffect_Union.IOpenTraceSpline => IOpenTraceSplineVerify.Verify(verifier, tablePos), 
			IToggleScanSplineEffect_Union.ICloseTraceSpline => ICloseTraceSplineVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
