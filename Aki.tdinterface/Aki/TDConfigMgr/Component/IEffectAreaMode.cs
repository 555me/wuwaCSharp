using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEffectAreaMode
{
	protected Aki.TDConfigMgr.Component.Fb.IEffectAreaMode? FbInstance;

	protected IEffectAreaMode_SetValue? PocoInterface;

	public virtual EEffectAreaType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EEffectAreaType.BuffArea;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IEffectAreaMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEffectAreaMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEffectAreaMode_SetValue());
	}

	public static IEffectAreaMode Create(Aki.TDConfigMgr.Component.Fb.IEffectAreaMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEffectAreaMode
		{
			FbInstance = instance
		};
	}

	public static IEffectAreaMode CreateFromSetValue(IEffectAreaMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEffectAreaMode
		{
			PocoInterface = value
		};
	}

	public IEffectAreaMode_SetValue ToSetValue()
	{
		return new IEffectAreaMode_SetValue
		{
			Type = Type
		};
	}
}
