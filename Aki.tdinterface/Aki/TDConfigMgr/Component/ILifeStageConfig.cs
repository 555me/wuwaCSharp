using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILifeStageConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ILifeStageConfig? FbInstance;

	protected ILifeStageConfig_SetValue? PocoInterface;

	public virtual float? PerformDuration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PerformDuration;
			}
			return PocoInterface?.PerformDuration;
		}
		set
		{
			GetOrCreatePoco().PerformDuration = value;
		}
	}

	private ILifeStageConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILifeStageConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILifeStageConfig_SetValue());
	}

	public static ILifeStageConfig Create(Aki.TDConfigMgr.Component.Fb.ILifeStageConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILifeStageConfig
		{
			FbInstance = instance
		};
	}

	public static ILifeStageConfig CreateFromSetValue(ILifeStageConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILifeStageConfig
		{
			PocoInterface = value
		};
	}

	public ILifeStageConfig_SetValue ToSetValue()
	{
		return new ILifeStageConfig_SetValue
		{
			PerformDuration = PerformDuration
		};
	}
}
