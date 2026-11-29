namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetPlayerCameraFocusT
{
	public TResetPlayerFocusTypeUnion ResetType { get; set; }

	public float FadeInTime { get; set; }

	public bool CannotInterrupt { get; set; }

	public float Duration { get; set; }

	public byte NullMask { get; set; }

	public IResetPlayerCameraFocusT()
	{
		ResetType = null;
		FadeInTime = 0f;
		CannotInterrupt = false;
		Duration = 0f;
		NullMask = 0;
	}
}
