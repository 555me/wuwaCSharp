using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFailureStateTriggerT
{
	public List<TEntityGroupFailureConditionUnion> FailureConditions { get; set; }

	public IOperationsAfterEntityGroupFailureT FailureOperations { get; set; }

	public IFailureStateTriggerT()
	{
		FailureConditions = null;
		FailureOperations = null;
	}
}
