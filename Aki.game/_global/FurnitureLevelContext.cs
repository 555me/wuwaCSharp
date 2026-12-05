using UnrealEngine;

public class FurnitureLevelContext
{
	public ULevelStreamingDynamic? LevelStreamingDynamic;

	public readonly Transform Transform;

	public readonly string PrefabPath;

	public FurnitureLevelContext(Transform transform, string prefabPath)
	{
		Transform = transform;
		PrefabPath = prefabPath;
	}
}
