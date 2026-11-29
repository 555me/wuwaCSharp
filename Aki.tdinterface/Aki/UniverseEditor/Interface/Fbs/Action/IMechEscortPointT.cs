namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMechEscortPointT
{
	public int SplinePointIndex { get; set; }

	public float ForwardOffset { get; set; }

	public float Radius { get; set; }

	public float Angle { get; set; }

	public TEnterMovieCameraTypeUnion MovieCamera { get; set; }

	public IMechEscortPointT()
	{
		SplinePointIndex = 0;
		ForwardOffset = 0f;
		Radius = 0f;
		Angle = 0f;
		MovieCamera = null;
	}
}
