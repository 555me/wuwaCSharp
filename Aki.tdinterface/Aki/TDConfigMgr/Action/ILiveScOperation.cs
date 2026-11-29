using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ILiveScOperation
{
	protected Aki.TDConfigMgr.Action.Fb.ILiveScOperation? FbInstance;

	protected ILiveScOperation_SetValue? PocoInterface;

	public virtual ELiveScOperationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ELiveScOperationType.Send;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILiveScOperation_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILiveScOperation 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILiveScOperation_SetValue());
	}

	public static ILiveScOperation Create(Aki.TDConfigMgr.Action.Fb.ILiveScOperation? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILiveScOperation
		{
			FbInstance = instance
		};
	}

	public static ILiveScOperation CreateFromSetValue(ILiveScOperation_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILiveScOperation
		{
			PocoInterface = value
		};
	}

	public ILiveScOperation_SetValue ToSetValue()
	{
		return new ILiveScOperation_SetValue
		{
			Type = Type
		};
	}
}
