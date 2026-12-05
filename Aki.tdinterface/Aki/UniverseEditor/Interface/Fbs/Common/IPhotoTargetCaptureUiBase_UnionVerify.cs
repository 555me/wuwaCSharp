using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public static class IPhotoTargetCaptureUiBase_UnionVerify
{
	public static bool Verify(Verifier verifier, byte typeId, uint tablePos)
	{
		bool flag = true;
		return (IPhotoTargetCaptureUiBase_Union)typeId switch
		{
			IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiBase => IPhotoTargetCaptureUiBaseVerify.Verify(verifier, tablePos), 
			IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiRequiredPointsCenter => IPhotoTargetCaptureUiRequiredPointsCenterVerify.Verify(verifier, tablePos), 
			IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiEntityZero => IPhotoTargetCaptureUiEntityZeroVerify.Verify(verifier, tablePos), 
			IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiEachRequiredPoints => IPhotoTargetCaptureUiEachRequiredPointsVerify.Verify(verifier, tablePos), 
			IPhotoTargetCaptureUiBase_Union.IPhotoTargetCaptureUiCustomPoints => IPhotoTargetCaptureUiCustomPointsVerify.Verify(verifier, tablePos), 
			_ => true, 
		};
	}
}
