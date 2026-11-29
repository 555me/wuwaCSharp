using System;

namespace CSharpScript.Game.LevelGamePlay;

public class InstanceDungeonContext : GeneralContext
{
	public int? InstanceDungeonId = 0;

	public InstanceDungeonContext()
	{
		Type = EGeneralContextType.InstanceDungeon;
	}

	public override void Reset()
	{
		InstanceDungeonId = 0;
	}

	public static InstanceDungeonContext Create(int instanceDungeonId = 0, int nodeId = 0, Nullable subType = null)
	{
		InstanceDungeonContext obj = GeneralContext.GetObj(EGeneralContextType.InstanceDungeon, subType, () => new InstanceDungeonContext()) as InstanceDungeonContext;
		obj.InstanceDungeonId = instanceDungeonId;
		return obj;
	}
}
