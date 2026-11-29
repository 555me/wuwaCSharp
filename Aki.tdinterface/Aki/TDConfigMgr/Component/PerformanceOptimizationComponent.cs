using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class PerformanceOptimizationComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.PerformanceOptimizationComponent? FbInstance;

	protected new PerformanceOptimizationComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual List<IPerformanceOptimization> PerformanceOptimizationList
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformanceOptimizationList;
			}
			return PocoInterface?.PerformanceOptimizationList;
		}
		set
		{
			GetOrCreatePoco().PerformanceOptimizationList = value;
		}
	}

	private PerformanceOptimizationComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PerformanceOptimizationComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PerformanceOptimizationComponent_SetValue());
	}

	public static PerformanceOptimizationComponent Create(Aki.TDConfigMgr.Component.Fb.PerformanceOptimizationComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PerformanceOptimizationComponent
		{
			FbInstance = instance
		};
	}

	public static PerformanceOptimizationComponent CreateFromSetValue(PerformanceOptimizationComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PerformanceOptimizationComponent
		{
			PocoInterface = value
		};
	}

	public new PerformanceOptimizationComponent_SetValue ToSetValue()
	{
		return new PerformanceOptimizationComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			PerformanceOptimizationList = PerformanceOptimizationList
		};
	}
}
