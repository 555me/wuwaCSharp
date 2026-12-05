using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay;

public class ActionSpawnDestructibleActorWithTrackCapability : ActionParams
{
	public SpawnDestructibleActorWithTrackCapability SpawnDestructibleParam { get; }

	public ActionSpawnDestructibleActorWithTrackCapability(SpawnDestructibleActorWithTrackCapability spawnDestructibleParam)
	{
		SpawnDestructibleParam = spawnDestructibleParam;
	}
}
