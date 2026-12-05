namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPhotographCameraCheckAspectRatioTypeT
{
	public EPhotographCameraCheckType Type { get; set; }

	public int AspectRatioTypeId { get; set; }

	public IPhotographCameraCheckAspectRatioTypeT()
	{
		Type = EPhotographCameraCheckType.CameraTemplate;
		AspectRatioTypeId = 0;
	}
}
