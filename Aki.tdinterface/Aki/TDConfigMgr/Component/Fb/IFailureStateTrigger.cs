using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IFailureStateTrigger
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IFailureStateTrigger Instance;

	private List<Aki.TDConfigMgr.Component.IEntityGroupFailureCondition> _FailureConditionsCache;

	private bool _FailureConditionsInited;

	private IOperationsAfterEntityGroupFailure? _FailureOperationsCache;

	private bool _FailureOperationsInited;

	public virtual List<Aki.TDConfigMgr.Component.IEntityGroupFailureCondition> FailureConditions
	{
		get
		{
			if (_FailureConditionsInited)
			{
				return _FailureConditionsCache;
			}
			_FailureConditionsInited = true;
			_FailureConditionsCache = ComponentReadHelper.ReadIFailureStateTrigger_FailureConditions(Instance);
			return _FailureConditionsCache;
		}
	}

	public virtual IOperationsAfterEntityGroupFailure FailureOperations
	{
		get
		{
			if (_FailureOperationsInited)
			{
				return _FailureOperationsCache;
			}
			_FailureOperationsInited = true;
			_FailureOperationsCache = IOperationsAfterEntityGroupFailure.Create(Instance.FailureOperations);
			return _FailureOperationsCache;
		}
	}

	public static IFailureStateTrigger Create(Aki.UniverseEditor.Interface.Fbs.Component.IFailureStateTrigger? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFailureStateTrigger
		{
			Instance = instance.Value
		};
	}
}
