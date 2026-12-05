using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundFadeInEffectTypeBaseConverter))]
public class IFadeBackgroundFadeInEffectTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeInEffectTypeBase? FbInstance;

	protected IFadeBackgroundFadeInEffectTypeBase_SetValue? PocoInterface;

	public virtual EFadeBackgroundFadeInEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFadeBackgroundFadeInEffectType.Black;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFadeBackgroundFadeInEffectTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundFadeInEffectTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundFadeInEffectTypeBase_SetValue());
	}

	public static IFadeBackgroundFadeInEffectTypeBase Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeInEffectTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffectTypeBase
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundFadeInEffectTypeBase CreateFromSetValue(IFadeBackgroundFadeInEffectTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffectTypeBase
		{
			PocoInterface = value
		};
	}

	public IFadeBackgroundFadeInEffectTypeBase_SetValue ToSetValue()
	{
		return new IFadeBackgroundFadeInEffectTypeBase_SetValue
		{
			Type = Type
		};
	}
}
