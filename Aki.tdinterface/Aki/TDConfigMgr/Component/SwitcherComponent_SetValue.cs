using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class SwitcherComponent_SetValue
{
	public bool? Disabled;

	public string Content;

	public string Icon;

	public bool? EdIsLocked;

	public List<ActionInfo> OnActions;

	public List<ActionInfo> OffActions;
}
