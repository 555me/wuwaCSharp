using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHookPerformanceConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IHookPerformanceConfig? FbInstance;

	protected IHookPerformanceConfig_SetValue? PocoInterface;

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

	private IHookPerformanceConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHookPerformanceConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHookPerformanceConfig_SetValue());
	}

	public static IHookPerformanceConfig Create(Aki.TDConfigMgr.Component.Fb.IHookPerformanceConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHookPerformanceConfig
		{
			FbInstance = instance
		};
	}

	public static IHookPerformanceConfig CreateFromSetValue(IHookPerformanceConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHookPerformanceConfig
		{
			PocoInterface = value
		};
	}

	public IHookPerformanceConfig_SetValue ToSetValue()
	{
		return new IHookPerformanceConfig_SetValue
		{
			HookEffectBuffId = HookEffectBuffId
		};
	}
}
