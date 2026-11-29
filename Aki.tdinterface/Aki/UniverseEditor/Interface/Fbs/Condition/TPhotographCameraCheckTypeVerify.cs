using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public static class TPhotographCameraCheckTypeVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPhotographCameraCheckType)typeId switch
		{
			TPhotographCameraCheckType.IPhotographCameraCheckAspectRatioType => IPhotographCameraCheckAspectRatioTypeVerify.Verify(verifier, tablePos), 
			TPhotographCameraCheckType.IPhotographCameraCheckBlurIntensity => IPhotographCameraCheckBlurIntensityVerify.Verify(verifier, tablePos), 
			TPhotographCameraCheckType.IPhotographCameraCheckTemplate => IPhotographCameraCheckTemplateVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
