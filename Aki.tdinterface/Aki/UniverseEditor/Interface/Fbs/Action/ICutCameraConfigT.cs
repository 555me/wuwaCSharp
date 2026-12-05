namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICutCameraConfigT
{
	public ICameraParamsT CameraParams { get; set; }

	public IPlayFlowT CutFlow { get; set; }

	public ICutCameraTimeParamsT CutTimeParams { get; set; }

	public ICutCameraConfigT()
	{
		CameraParams = null;
		CutFlow = null;
		CutTimeParams = null;
	}
}
