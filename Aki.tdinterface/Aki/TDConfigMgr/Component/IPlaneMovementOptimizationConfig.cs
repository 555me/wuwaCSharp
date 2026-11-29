using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPlaneMovementOptimizationConfig : IPerformanceOptimization
{
	protected new Aki.TDConfigMgr.Component.Fb.IPlaneMovementOptimizationConfig? FbInstance;

	protected new IPlaneMovementOptimizationConfig_SetValue? PocoInterface;

	public override EPerformanceOptimizationType Type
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

	private IPlaneMovementOptimizationConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPlaneMovementOptimizationConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPlaneMovementOptimizationConfig_SetValue());
	}

	public static IPlaneMovementOptimizationConfig Create(Aki.TDConfigMgr.Component.Fb.IPlaneMovementOptimizationConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPlaneMovementOptimizationConfig
		{
			FbInstance = instance
		};
	}

	public static IPlaneMovementOptimizationConfig CreateFromSetValue(IPlaneMovementOptimizationConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPlaneMovementOptimizationConfig
		{
			PocoInterface = value
		};
	}

	public new IPlaneMovementOptimizationConfig_SetValue ToSetValue()
	{
		return new IPlaneMovementOptimizationConfig_SetValue
		{
			Type = Type
		};
	}
}
