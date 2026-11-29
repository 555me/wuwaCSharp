namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraDataT
{
	public IFlowTemplateModeT Camera { get; set; }

	public ISetCameraAnimT CameraAnim { get; set; }

	public ICameraDataT()
	{
		Camera = null;
		CameraAnim = null;
	}
}
