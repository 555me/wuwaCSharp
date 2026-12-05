namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IIntervalSplineSpawnT
{
	public EPathDrivenActorSpawnType Type { get; set; }

	public string ActorBlueprintPath { get; set; }

	public IPathDrivenActorSplineMoveT MoveMode { get; set; }

	public float SpawnInterval { get; set; }

	public int MaxActiveCount { get; set; }

	public float MaxSpawnInterval { get; set; }

	public IPathDrivenActorInitialSpawnConfigT InitialSpawnConfig { get; set; }

	public IIntervalSplineSpawnAllActorAudioT AudioConfig { get; set; }

	public byte NullMask { get; set; }

	public IIntervalSplineSpawnT()
	{
		Type = EPathDrivenActorSpawnType.IntervalSplineSpawn;
		ActorBlueprintPath = null;
		MoveMode = null;
		SpawnInterval = 0f;
		MaxActiveCount = 0;
		MaxSpawnInterval = 0f;
		InitialSpawnConfig = null;
		AudioConfig = null;
		NullMask = 0;
	}
}
