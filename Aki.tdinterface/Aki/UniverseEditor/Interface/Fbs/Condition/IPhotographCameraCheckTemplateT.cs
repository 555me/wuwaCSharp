namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPhotographCameraCheckTemplateT
{
	public EPhotographCameraCheckType Type { get; set; }

	public int TemplateId { get; set; }

	public IPhotographCameraCheckTemplateT()
	{
		Type = EPhotographCameraCheckType.CameraTemplate;
		TemplateId = 0;
	}
}
