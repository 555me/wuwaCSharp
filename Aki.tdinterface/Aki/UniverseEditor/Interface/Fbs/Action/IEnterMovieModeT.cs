namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterMovieModeT
{
	public IMovieCameraConfigT MovieCameraConfig { get; set; }

	public IEnableFuncConfigT EnableFuncConfig { get; set; }

	public float BorderAnimDuration { get; set; }

	public TEnterMovieModeDurationTypeUnion DurationType { get; set; }

	public bool AutoExitInFlow { get; set; }

	public byte NullMask { get; set; }

	public IEnterMovieModeT()
	{
		MovieCameraConfig = null;
		EnableFuncConfig = null;
		BorderAnimDuration = 0f;
		DurationType = null;
		AutoExitInFlow = false;
		NullMask = 0;
	}
}
