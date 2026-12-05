using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class IOperationsAfterEntityGroupFailure_SetValue
{
	public bool? IsResetState;

	public List<ActionInfo>? Actions;
}
