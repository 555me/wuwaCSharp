namespace CSharpScript.Game.Camera;

public class CameraSpecificLockEntity(int entityId, int priority, int id, ECameraSpecificLockGroup group = ECameraSpecificLockGroup.Normal) : CameraSpecificLockTarget(ECameraSpecificLockType.Entity, id, priority, group)
{
	public int EntityId { get; } = entityId;

	public override bool IsValid()
	{
		return CharacterModel.Instance.GetHandle(EntityId)?.Valid ?? false;
	}
}
