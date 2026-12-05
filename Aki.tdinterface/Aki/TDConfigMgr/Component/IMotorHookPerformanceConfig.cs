using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMotorHookPerformanceConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IMotorHookPerformanceConfig? FbInstance;

	protected IMotorHookPerformanceConfig_SetValue? PocoInterface;

	public virtual long? HookEffectBuffId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HookEffectBuffId;
			}
			return PocoInterface?.HookEffectBuffId;
		}
		set
		{
			GetOrCreatePoco().HookEffectBuffId = value;
		}
	}

	private IMotorHookPerformanceConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMotorHookPerformanceConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMotorHookPerformanceConfig_SetValue());
	}

	public static IMotorHookPerformanceConfig Create(Aki.TDConfigMgr.Component.Fb.IMotorHookPerformanceConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMotorHookPerformanceConfig
		{
			FbInstance = instance
		};
	}

	public static IMotorHookPerformanceConfig CreateFromSetValue(IMotorHookPerformanceConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMotorHookPerformanceConfig
		{
			PocoInterface = value
		};
	}

	public IMotorHookPerformanceConfig_SetValue ToSetValue()
	{
		return new IMotorHookPerformanceConfig_SetValue
		{
			HookEffectBuffId = HookEffectBuffId
		};
	}
}
