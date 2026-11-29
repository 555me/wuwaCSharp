using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Logic;

public class IDropPoolRuntime
{
	public int PoolId;

	public double LastSpawnTime;

	public DropCatchGameplayAttribute SpawnTimeInterval;

	public double LastSpawnPosX;

	public double SpawnPosInterval;

	public IAliasTable AliasTable;

	public List<double> TimeRange = new List<double>();
}
