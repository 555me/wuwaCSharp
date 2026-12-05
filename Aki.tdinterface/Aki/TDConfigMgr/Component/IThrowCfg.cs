using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IThrowCfg
{
	protected Aki.TDConfigMgr.Component.Fb.IThrowCfg? FbInstance;

	protected IThrowCfg_SetValue? PocoInterface;

	public virtual IThrowMotion MotionConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MotionConfig;
			}
			return PocoInterface?.MotionConfig;
		}
		set
		{
			GetOrCreatePoco().MotionConfig = value;
		}
	}

	private IThrowCfg_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IThrowCfg 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IThrowCfg_SetValue());
	}

	public static IThrowCfg Create(Aki.TDConfigMgr.Component.Fb.IThrowCfg? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IThrowCfg
		{
			FbInstance = instance
		};
	}

	public static IThrowCfg CreateFromSetValue(IThrowCfg_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IThrowCfg
		{
			PocoInterface = value
		};
	}

	public IThrowCfg_SetValue ToSetValue()
	{
		return new IThrowCfg_SetValue
		{
			MotionConfig = MotionConfig
		};
	}
}
