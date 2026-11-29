using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ICheckFlowLookAtTarget
{
	protected Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAtTarget? FbInstance;

	protected ICheckFlowLookAtTarget_SetValue? PocoInterface;

	public virtual ECheckFlowLookAtTargetType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ECheckFlowLookAtTargetType.Entity;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ICheckFlowLookAtTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICheckFlowLookAtTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICheckFlowLookAtTarget_SetValue());
	}

	public static ICheckFlowLookAtTarget Create(Aki.TDConfigMgr.Action.Fb.ICheckFlowLookAtTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICheckFlowLookAtTarget
		{
			FbInstance = instance
		};
	}

	public static ICheckFlowLookAtTarget CreateFromSetValue(ICheckFlowLookAtTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICheckFlowLookAtTarget
		{
			PocoInterface = value
		};
	}

	public ICheckFlowLookAtTarget_SetValue ToSetValue()
	{
		return new ICheckFlowLookAtTarget_SetValue
		{
			Type = Type
		};
	}
}
