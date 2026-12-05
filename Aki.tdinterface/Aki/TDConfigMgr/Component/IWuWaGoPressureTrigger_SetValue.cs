using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoPressureTrigger_SetValue
{
	public EWuWaGoEntityType Type;

	public IWuWaGoGridLinkData LinkData;

	public List<ActionInfo> EnterActionList;

	public List<ActionInfo> ExitActionList;
}
