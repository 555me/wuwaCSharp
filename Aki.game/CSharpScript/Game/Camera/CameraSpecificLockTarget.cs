namespace CSharpScript.Game.Camera;

public abstract class CameraSpecificLockTarget(ECameraSpecificLockType type, int id, int priority, ECameraSpecificLockGroup group = ECameraSpecificLockGroup.Normal)
{
	public bool MarkDelete;

	public ECameraSpecificLockType Type { get; } = type;

	public int Id { get; } = id;

	public int Priority { get; } = priority;

	public ECameraSpecificLockGroup Group { get; } = group;

	public virtual bool IsValid()
	{
		return true;
	}
}
