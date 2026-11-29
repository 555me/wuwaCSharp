using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundFadeOutEffectTypeBaseConverter))]
public class IFadeBackgroundFadeOutEffectTypeBase
{
	protected Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeOutEffectTypeBase? FbInstance;

	protected IFadeBackgroundFadeOutEffectTypeBase_SetValue? PocoInterface;

	public virtual EFadeBackgroundFadeOutEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFadeBackgroundFadeOutEffectType.Black;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IFadeBackgroundFadeOutEffectTypeBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundFadeOutEffectTypeBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundFadeOutEffectTypeBase_SetValue());
	}

	public static IFadeBackgroundFadeOutEffectTypeBase Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeOutEffectTypeBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffectTypeBase
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundFadeOutEffectTypeBase CreateFromSetValue(IFadeBackgroundFadeOutEffectTypeBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffectTypeBase
		{
			PocoInterface = value
		};
	}

	public IFadeBackgroundFadeOutEffectTypeBase_SetValue ToSetValue()
	{
		return new IFadeBackgroundFadeOutEffectTypeBase_SetValue
		{
			Type = Type
		};
	}
}
