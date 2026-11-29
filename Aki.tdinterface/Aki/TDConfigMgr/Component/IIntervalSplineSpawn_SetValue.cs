namespace Aki.TDConfigMgr.Component;

public class IIntervalSplineSpawn_SetValue
{
	public EPathDrivenActorSpawnType Type;

	public string ActorBlueprintPath;

	public IPathDrivenActorSplineMove MoveMode;

	public float SpawnInterval;

	public int? MaxActiveCount;

	public float? MaxSpawnInterval;

	public IPathDrivenActorInitialSpawnConfig? InitialSpawnConfig;

	public IIntervalSplineSpawnAllActorAudio? AudioConfig;
}
