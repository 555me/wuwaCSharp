using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IEndState
{
	protected Aki.TDConfigMgr.Action.Fb.IEndState? FbInstance;

	protected IEndState_SetValue? PocoInterface;

	public virtual List<int>? StayFlowMontageActors
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.StayFlowMontageActors;
			}
			return PocoInterface?.StayFlowMontageActors;
		}
		set
		{
			GetOrCreatePoco().StayFlowMontageActors = value;
		}
	}

	private IEndState_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEndState 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEndState_SetValue());
	}

	public static IEndState Create(Aki.TDConfigMgr.Action.Fb.IEndState? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEndState
		{
			FbInstance = instance
		};
	}

	public static IEndState CreateFromSetValue(IEndState_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEndState
		{
			PocoInterface = value
		};
	}

	public IEndState_SetValue ToSetValue()
	{
		return new IEndState_SetValue
		{
			StayFlowMontageActors = StayFlowMontageActors
		};
	}
}
