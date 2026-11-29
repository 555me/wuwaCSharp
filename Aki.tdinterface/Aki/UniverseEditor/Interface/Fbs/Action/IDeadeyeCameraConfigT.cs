namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IDeadeyeCameraConfigT
{
	public int LookAtPointId { get; set; }

	public int SubLensTag { get; set; }

	public float TransitionTime { get; set; }

	public byte NullMask { get; set; }

	public IDeadeyeCameraConfigT()
	{
		LookAtPointId = 0;
		SubLensTag = 0;
		TransitionTime = 0f;
		NullMask = 0;
	}
}
