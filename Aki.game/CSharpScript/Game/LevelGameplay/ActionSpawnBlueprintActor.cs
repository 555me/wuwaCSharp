using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay;

public class ActionSpawnBlueprintActor : ActionParams
{
	public ISpawnDestructibleStoneTrackTargetWhileRotate SpawnBlueprintParam { get; }

	public ActionSpawnBlueprintActor(ISpawnDestructibleStoneTrackTargetWhileRotate spawnBlueprintParam)
	{
		SpawnBlueprintParam = spawnBlueprintParam;
	}
}
