using System.Collections.Generic;
using CSharpScript.Game.Module.Map.Mark;

public class PunishReportSettlementViewParams(int treeConfigId, List<EPunishReportTargetState> states)
{
	public int TreeConfigId = treeConfigId;

	public List<EPunishReportTargetState> States = states;
}
