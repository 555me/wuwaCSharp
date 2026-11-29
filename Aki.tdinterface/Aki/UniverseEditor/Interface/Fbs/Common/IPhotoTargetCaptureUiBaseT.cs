namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IPhotoTargetCaptureUiBaseT
{
	public EPhotoTargetCaptureUiType Type { get; set; }

	public IPhotoTargetCaptureUiBaseT()
	{
		Type = EPhotoTargetCaptureUiType.RequiredPointsCenter;
	}
}
