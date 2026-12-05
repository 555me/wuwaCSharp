using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IChangeTimerType
{
	protected Aki.TDConfigMgr.Action.Fb.IChangeTimerType? FbInstance;

	protected IChangeTimerType_SetValue? PocoInterface;

	public virtual EChangeTimerType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EChangeTimerType.Add;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IChangeTimerType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IChangeTimerType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IChangeTimerType_SetValue());
	}

	public static IChangeTimerType Create(Aki.TDConfigMgr.Action.Fb.IChangeTimerType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IChangeTimerType
		{
			FbInstance = instance
		};
	}

	public static IChangeTimerType CreateFromSetValue(IChangeTimerType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IChangeTimerType
		{
			PocoInterface = value
		};
	}

	public IChangeTimerType_SetValue ToSetValue()
	{
		return new IChangeTimerType_SetValue
		{
			Type = Type
		};
	}
}
