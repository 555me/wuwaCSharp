using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInitStateBarrierLock : IInitState
{
	protected new Aki.TDConfigMgr.Component.Fb.IInitStateBarrierLock? FbInstance;

	protected new IInitStateBarrierLock_SetValue? PocoInterface;

	public override EInitStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInitStateType.Birth;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInitStateBarrierLock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInitStateBarrierLock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInitStateBarrierLock_SetValue());
	}

	public static IInitStateBarrierLock Create(Aki.TDConfigMgr.Component.Fb.IInitStateBarrierLock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInitStateBarrierLock
		{
			FbInstance = instance
		};
	}

	public static IInitStateBarrierLock CreateFromSetValue(IInitStateBarrierLock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInitStateBarrierLock
		{
			PocoInterface = value
		};
	}

	public new IInitStateBarrierLock_SetValue ToSetValue()
	{
		return new IInitStateBarrierLock_SetValue
		{
			Type = Type
		};
	}
}
