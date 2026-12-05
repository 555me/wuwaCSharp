using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class IPhotographCameraCheckType_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPhotographCameraCheckType_Union)typeId switch
		{
			IPhotographCameraCheckType_Union.IPhotographCameraCheckType => IPhotographCameraCheckTypeVerify.Verify(verifier, tablePos), 
			IPhotographCameraCheckType_Union.IPhotographCameraCheckTemplate => IPhotographCameraCheckTemplateVerify.Verify(verifier, tablePos), 
			IPhotographCameraCheckType_Union.IPhotographCameraCheckAspectRatioType => IPhotographCameraCheckAspectRatioTypeVerify.Verify(verifier, tablePos), 
			IPhotographCameraCheckType_Union.IPhotographCameraCheckBlurIntensity => IPhotographCameraCheckBlurIntensityVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
