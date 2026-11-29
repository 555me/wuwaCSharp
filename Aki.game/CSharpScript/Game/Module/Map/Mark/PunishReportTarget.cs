using System.Collections.Generic;

namespace CSharpScript.Game.Module.Map.Mark;

public class PunishReportTarget
{
	public required List<EPunishReportTargetState> States;

	public required List<string> ConditionTxtIds;

	public required long GetBoxNum;
}
