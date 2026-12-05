using System.Collections.Generic;

public class FormationViewSwitchCache
{
	public int EditFormationId;

	public int GoBattleFormationId;

	public Dictionary<int, int[]> EditingSnapshot = new Dictionary<int, int[]>();

	public long SwitchStartTimeMs;
}
