using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class TrampleUe5Component_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public bool IsDisposable;

	public List<ActionInfo> TriggerActions;

	public List<ActionInfo> RecoveryActions;
}
