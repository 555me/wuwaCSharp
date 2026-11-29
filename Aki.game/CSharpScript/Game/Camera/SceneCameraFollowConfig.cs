namespace CSharpScript.Game.Camera;

public class SceneCameraFollowConfig
{
	public ESceneCameraFollowTargetType TargetType;

	public int EntityId;

	public SceneCameraFollowConfig Set(ESceneCameraFollowTargetType targetType, int entityId = 0)
	{
		TargetType = targetType;
		EntityId = entityId;
		return this;
	}

	public void DeepCopy(SceneCameraFollowConfig source)
	{
		TargetType = source.TargetType;
		EntityId = source.EntityId;
	}

	public void Reset()
	{
		TargetType = ESceneCameraFollowTargetType.Player;
		EntityId = 0;
	}
}
