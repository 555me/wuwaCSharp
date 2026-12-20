namespace CSharpScript.Game.Camera;

public class CameraSpecificLocLocation(Vector location, int priority, int id, ECameraSpecificLockGroup group = ECameraSpecificLockGroup.Normal, bool IsEnableSoftLock = true) : CameraSpecificLockTarget(ECameraSpecificLockType.Location, id, priority, group, IsEnableSoftLock)
{
	public Vector Location { get; } = location;
}
