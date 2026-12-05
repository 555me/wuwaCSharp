using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineCheckpointT
{
	public EShowTimelineType Type { get; set; }

	public bool IsEnabled { get; set; }

	public int CheckpointId { get; set; }

	public int ActiveRoleId { get; set; }

	public List<IShowTimelineRoleStateT> RoleStates { get; set; }

	public List<IShowTimelineMonsterStateT> MonsterStates { get; set; }

	public ICheckpointDisplay_UnionUnion DisplayConfig { get; set; }

	public string CustomName { get; set; }

	public IPosAT PlayerPosition { get; set; }

	public IPosAT MonsterPosition { get; set; }

	public IShowTimelineCheckpointT()
	{
		Type = EShowTimelineType.Checkpoint;
		IsEnabled = false;
		CheckpointId = 0;
		ActiveRoleId = 0;
		RoleStates = null;
		MonsterStates = null;
		DisplayConfig = null;
		CustomName = null;
		PlayerPosition = null;
		MonsterPosition = null;
	}
}
