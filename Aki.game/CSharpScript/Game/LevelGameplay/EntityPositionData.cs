using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay;

public class EntityPositionData
{
	public int EntityId { get; }

	public PosA Pos { get; }

	public EntityPositionData(int entityId, PosA pos)
	{
		EntityId = entityId;
		Pos = pos;
	}
}
