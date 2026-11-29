using System.Collections.Generic;

namespace Aki.TDConfigMgr.Component;

public class IFailureStateTrigger_SetValue
{
	public List<IEntityGroupFailureCondition> FailureConditions;

	public IOperationsAfterEntityGroupFailure FailureOperations;
}
