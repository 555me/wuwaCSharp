using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPerformanceOptimization
{
	protected Aki.TDConfigMgr.Component.Fb.IPerformanceOptimization? FbInstance;

	protected IPerformanceOptimization_SetValue? PocoInterface;

	public virtual EPerformanceOptimizationType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPerformanceOptimizationType.PlaneMovementOptimization;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IPerformanceOptimization_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPerformanceOptimization 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPerformanceOptimization_SetValue());
	}

	public static IPerformanceOptimization Create(Aki.TDConfigMgr.Component.Fb.IPerformanceOptimization? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPerformanceOptimization
		{
			FbInstance = instance
		};
	}

	public static IPerformanceOptimization CreateFromSetValue(IPerformanceOptimization_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPerformanceOptimization
		{
			PocoInterface = value
		};
	}

	public IPerformanceOptimization_SetValue ToSetValue()
	{
		return new IPerformanceOptimization_SetValue
		{
			Type = Type
		};
	}
}
