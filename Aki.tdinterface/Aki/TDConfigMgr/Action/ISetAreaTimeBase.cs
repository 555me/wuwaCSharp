using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISetAreaTimeBase
{
	protected Aki.TDConfigMgr.Action.Fb.ISetAreaTimeBase? FbInstance;

	protected ISetAreaTimeBase_SetValue? PocoInterface;

	public virtual ESetAreaTime Type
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

	private ISetAreaTimeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISetAreaTimeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISetAreaTimeBase_SetValue());
	}

	public static ISetAreaTimeBase Create(Aki.TDConfigMgr.Action.Fb.ISetAreaTimeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISetAreaTimeBase
		{
			FbInstance = instance
		};
	}

	public static ISetAreaTimeBase CreateFromSetValue(ISetAreaTimeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISetAreaTimeBase
		{
			PocoInterface = value
		};
	}

	public ISetAreaTimeBase_SetValue ToSetValue()
	{
		return new ISetAreaTimeBase_SetValue
		{
			Type = Type
		};
	}
}
