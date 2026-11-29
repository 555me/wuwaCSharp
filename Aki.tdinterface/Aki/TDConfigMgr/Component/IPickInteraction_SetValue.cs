using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IPickInteraction_SetValue
{
	public EPickInteraction Type;

	public List<ActionInfo>? CheckedActions;

	public List<ActionInfo>? UncheckedActions;
}
