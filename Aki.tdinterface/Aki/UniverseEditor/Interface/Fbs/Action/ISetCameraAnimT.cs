namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISetCameraAnimT
{
	public string CameraAnimDataAsset { get; set; }

	public float Speed { get; set; }

	public bool UseNoise { get; set; }

	public byte NullMask { get; set; }

	public ISetCameraAnimT()
	{
		CameraAnimDataAsset = null;
		Speed = 0f;
		UseNoise = false;
		NullMask = 0;
	}
}
