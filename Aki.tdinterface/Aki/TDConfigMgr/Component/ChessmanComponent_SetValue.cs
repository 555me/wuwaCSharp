using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class ChessmanComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<ActionInfo>? StartMovingActions;

	public List<ActionInfo>? EndMovingActions;
}
