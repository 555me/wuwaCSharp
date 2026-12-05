using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IColorStrategyOfSplineEffectType
{
	protected Aki.TDConfigMgr.Component.Fb.IColorStrategyOfSplineEffectType? FbInstance;

	protected IColorStrategyOfSplineEffectType_SetValue? PocoInterface;

	public virtual EColorChangeStrategyOfSplineEffect Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EColorChangeStrategyOfSplineEffect.RGB;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IColorStrategyOfSplineEffectType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IColorStrategyOfSplineEffectType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IColorStrategyOfSplineEffectType_SetValue());
	}

	public static IColorStrategyOfSplineEffectType Create(Aki.TDConfigMgr.Component.Fb.IColorStrategyOfSplineEffectType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IColorStrategyOfSplineEffectType
		{
			FbInstance = instance
		};
	}

	public static IColorStrategyOfSplineEffectType CreateFromSetValue(IColorStrategyOfSplineEffectType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IColorStrategyOfSplineEffectType
		{
			PocoInterface = value
		};
	}

	public IColorStrategyOfSplineEffectType_SetValue ToSetValue()
	{
		return new IColorStrategyOfSplineEffectType_SetValue
		{
			Type = Type
		};
	}
}
