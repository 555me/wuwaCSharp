namespace CSharpScript.Game.Camera;

public class CameraSpecificLocLocation(Vector location, int priority, int id, ECameraSpecificLockGroup group = ECameraSpecificLockGroup.Normal) : CameraSpecificLockTarget(ECameraSpecificLockType.Location, id, priority, group)
{
	public Vector Location { get; } = location;
}
