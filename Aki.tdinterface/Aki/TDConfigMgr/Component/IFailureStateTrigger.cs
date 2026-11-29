using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFailureStateTrigger
{
	protected Aki.TDConfigMgr.Component.Fb.IFailureStateTrigger? FbInstance;

	protected IFailureStateTrigger_SetValue? PocoInterface;

	private IOperationsAfterEntityGroupFailure _FailureOperationsCache;

	private bool _FailureOperationsInited;

	public virtual List<IEntityGroupFailureCondition> FailureConditions
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FailureConditions;
			}
			return PocoInterface?.FailureConditions;
		}
		set
		{
			GetOrCreatePoco().FailureConditions = value;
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
			if (FbInstance != null)
			{
				_FailureOperationsCache = IOperationsAfterEntityGroupFailure.Create(FbInstance.FailureOperations);
			}
			else
			{
				_FailureOperationsCache = PocoInterface?.FailureOperations;
			}
			return _FailureOperationsCache;
		}
		set
		{
			GetOrCreatePoco().FailureOperations = value;
			_FailureOperationsInited = false;
		}
	}

	private IFailureStateTrigger_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFailureStateTrigger 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFailureStateTrigger_SetValue());
	}

	public static IFailureStateTrigger Create(Aki.TDConfigMgr.Component.Fb.IFailureStateTrigger? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFailureStateTrigger
		{
			FbInstance = instance
		};
	}

	public static IFailureStateTrigger CreateFromSetValue(IFailureStateTrigger_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFailureStateTrigger
		{
			PocoInterface = value
		};
	}

	public IFailureStateTrigger_SetValue ToSetValue()
	{
		return new IFailureStateTrigger_SetValue
		{
			FailureConditions = FailureConditions,
			FailureOperations = FailureOperations
		};
	}
}
