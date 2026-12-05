namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPhotographCameraCheckTypeT
{
	public EPhotographCameraCheckType Type { get; set; }

	public IPhotographCameraCheckTypeT()
	{
		Type = EPhotographCameraCheckType.CameraTemplate;
	}
}
