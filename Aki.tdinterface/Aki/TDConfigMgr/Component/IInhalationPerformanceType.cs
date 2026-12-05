using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IInhalationPerformanceType
{
	protected Aki.TDConfigMgr.Component.Fb.IInhalationPerformanceType? FbInstance;

	protected IInhalationPerformanceType_SetValue? PocoInterface;

	public virtual EInhalationPerformanceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EInhalationPerformanceType.Role;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IInhalationPerformanceType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IInhalationPerformanceType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IInhalationPerformanceType_SetValue());
	}

	public static IInhalationPerformanceType Create(Aki.TDConfigMgr.Component.Fb.IInhalationPerformanceType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IInhalationPerformanceType
		{
			FbInstance = instance
		};
	}

	public static IInhalationPerformanceType CreateFromSetValue(IInhalationPerformanceType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IInhalationPerformanceType
		{
			PocoInterface = value
		};
	}

	public IInhalationPerformanceType_SetValue ToSetValue()
	{
		return new IInhalationPerformanceType_SetValue
		{
			Type = Type
		};
	}
}
