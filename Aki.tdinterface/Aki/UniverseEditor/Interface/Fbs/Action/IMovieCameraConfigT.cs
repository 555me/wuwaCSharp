namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMovieCameraConfigT
{
	public TEnterMovieCameraTypeUnion MovieCameraType { get; set; }

	public IMovieCameraConfigT()
	{
		MovieCameraType = null;
	}
}
