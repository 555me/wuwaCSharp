using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IDamageTextOptimizationConfig : IPerformanceOptimization
{
	protected new Aki.TDConfigMgr.Component.Fb.IDamageTextOptimizationConfig? FbInstance;

	protected new IDamageTextOptimizationConfig_SetValue? PocoInterface;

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

	public virtual bool? UseRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseRange;
			}
			return PocoInterface?.UseRange;
		}
		set
		{
			GetOrCreatePoco().UseRange = value;
		}
	}

	private IDamageTextOptimizationConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IDamageTextOptimizationConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IDamageTextOptimizationConfig_SetValue());
	}

	public static IDamageTextOptimizationConfig Create(Aki.TDConfigMgr.Component.Fb.IDamageTextOptimizationConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IDamageTextOptimizationConfig
		{
			FbInstance = instance
		};
	}

	public static IDamageTextOptimizationConfig CreateFromSetValue(IDamageTextOptimizationConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IDamageTextOptimizationConfig
		{
			PocoInterface = value
		};
	}

	public new IDamageTextOptimizationConfig_SetValue ToSetValue()
	{
		return new IDamageTextOptimizationConfig_SetValue
		{
			Type = Type,
			UseRange = UseRange
		};
	}
}
