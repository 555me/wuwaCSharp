using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetAreaTimeUnLock : ISetAreaTimeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.ISetAreaTimeUnLock? FbInstance;

	protected new ISetAreaTimeUnLock_SetValue? PocoInterface;

	public override ESetAreaTime Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESetAreaTime.Lock;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int> AreaIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaIds;
			}
			return PocoInterface?.AreaIds;
		}
		set
		{
			GetOrCreatePoco().AreaIds = value;
		}
	}

	private ISetAreaTimeUnLock_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetAreaTimeUnLock 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetAreaTimeUnLock_SetValue());
	}

	public static ISetAreaTimeUnLock Create(Aki.TDConfigMgr.Action.Fb.ISetAreaTimeUnLock? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetAreaTimeUnLock
		{
			FbInstance = instance
		};
	}

	public static ISetAreaTimeUnLock CreateFromSetValue(ISetAreaTimeUnLock_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetAreaTimeUnLock
		{
			PocoInterface = value
		};
	}

	public new ISetAreaTimeUnLock_SetValue ToSetValue()
	{
		return new ISetAreaTimeUnLock_SetValue
		{
			Type = Type,
			AreaIds = AreaIds
		};
	}
}
