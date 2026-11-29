using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ITimeScaleConfig
{
	protected Aki.TDConfigMgr.Component.Fb.ITimeScaleConfig? FbInstance;

	protected ITimeScaleConfig_SetValue? PocoInterface;

	public virtual bool IgnoreGlobalTimeScale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IgnoreGlobalTimeScale;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IgnoreGlobalTimeScale;
		}
		set
		{
			GetOrCreatePoco().IgnoreGlobalTimeScale = value;
		}
	}

	private ITimeScaleConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITimeScaleConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITimeScaleConfig_SetValue());
	}

	public static ITimeScaleConfig Create(Aki.TDConfigMgr.Component.Fb.ITimeScaleConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITimeScaleConfig
		{
			FbInstance = instance
		};
	}

	public static ITimeScaleConfig CreateFromSetValue(ITimeScaleConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITimeScaleConfig
		{
			PocoInterface = value
		};
	}

	public ITimeScaleConfig_SetValue ToSetValue()
	{
		return new ITimeScaleConfig_SetValue
		{
			IgnoreGlobalTimeScale = IgnoreGlobalTimeScale
		};
	}
}
