using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IFanEffectConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IFanEffectConfig? FbInstance;

	protected IFanEffectConfig_SetValue? PocoInterface;

	public virtual string EffectPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EffectPath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EffectPath;
		}
		set
		{
			GetOrCreatePoco().EffectPath = value;
		}
	}

	public virtual float DefaultEffectLength
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.DefaultEffectLength;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.DefaultEffectLength;
		}
		set
		{
			GetOrCreatePoco().DefaultEffectLength = value;
		}
	}

	public virtual string? HitEffectPath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.HitEffectPath;
			}
			return PocoInterface?.HitEffectPath;
		}
		set
		{
			GetOrCreatePoco().HitEffectPath = value;
		}
	}

	private IFanEffectConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFanEffectConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFanEffectConfig_SetValue());
	}

	public static IFanEffectConfig Create(Aki.TDConfigMgr.Component.Fb.IFanEffectConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFanEffectConfig
		{
			FbInstance = instance
		};
	}

	public static IFanEffectConfig CreateFromSetValue(IFanEffectConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFanEffectConfig
		{
			PocoInterface = value
		};
	}

	public IFanEffectConfig_SetValue ToSetValue()
	{
		return new IFanEffectConfig_SetValue
		{
			EffectPath = EffectPath,
			DefaultEffectLength = DefaultEffectLength,
			HitEffectPath = HitEffectPath
		};
	}
}
