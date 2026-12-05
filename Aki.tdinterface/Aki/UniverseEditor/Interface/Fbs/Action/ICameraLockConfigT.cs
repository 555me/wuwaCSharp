namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICameraLockConfigT
{
	public ICameraLockTargetPositionT LockTarget { get; set; }

	public ICameraLockParamsT CameraParams { get; set; }

	public ICameraLockConfigT()
	{
		LockTarget = null;
		CameraParams = null;
	}
}
