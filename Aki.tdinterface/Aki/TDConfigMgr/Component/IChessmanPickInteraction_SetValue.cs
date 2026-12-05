using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IChessmanPickInteraction_SetValue
{
	public EPickInteraction Type;

	public List<ActionInfo>? CheckedActions;

	public List<ActionInfo>? UncheckedActions;

	public int TargetChessboard;

	public string? AvailablePosEffect;
}
