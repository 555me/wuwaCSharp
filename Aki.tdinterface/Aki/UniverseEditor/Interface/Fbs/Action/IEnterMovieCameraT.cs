namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnterMovieCameraT
{
	public TEnterMovieCameraTypeUnion MovieCameraConfig { get; set; }

	public IEnterMovieCameraT()
	{
		MovieCameraConfig = null;
	}
}
