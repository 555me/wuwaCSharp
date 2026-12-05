using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class TPhotoTargetCaptureUiVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (TPhotoTargetCaptureUi)typeId switch
		{
			TPhotoTargetCaptureUi.IPhotoTargetCaptureUiCustomPoints => IPhotoTargetCaptureUiCustomPointsVerify.Verify(verifier, tablePos), 
			TPhotoTargetCaptureUi.IPhotoTargetCaptureUiEachRequiredPoints => IPhotoTargetCaptureUiEachRequiredPointsVerify.Verify(verifier, tablePos), 
			TPhotoTargetCaptureUi.IPhotoTargetCaptureUiEntityZero => IPhotoTargetCaptureUiEntityZeroVerify.Verify(verifier, tablePos), 
			TPhotoTargetCaptureUi.IPhotoTargetCaptureUiRequiredPointsCenter => IPhotoTargetCaptureUiRequiredPointsCenterVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
