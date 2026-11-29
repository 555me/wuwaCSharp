namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGazePerformanceT
{
	public float FadeInTime { get; set; }

	public float StayTime { get; set; }

	public float FadeOutTime { get; set; }

	public bool LockCamera { get; set; }

	public byte NullMask { get; set; }

	public IGazePerformanceT()
	{
		FadeInTime = 0f;
		StayTime = 0f;
		FadeOutTime = 0f;
		LockCamera = false;
		NullMask = 0;
	}
}
