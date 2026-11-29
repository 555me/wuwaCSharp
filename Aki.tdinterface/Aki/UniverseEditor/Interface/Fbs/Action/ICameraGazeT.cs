namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraGazeT
{
	public float FadeInTime { get; set; }

	public float StayTime { get; set; }

	public float FadeOutTime { get; set; }

	public bool LockCamera { get; set; }

	public int LockPriority { get; set; }

	public bool GazeInHook { get; set; }

	public byte NullMask { get; set; }

	public ICameraGazeT()
	{
		FadeInTime = 0f;
		StayTime = 0f;
		FadeOutTime = 0f;
		LockCamera = false;
		LockPriority = 0;
		GazeInHook = false;
		NullMask = 0;
	}
}
