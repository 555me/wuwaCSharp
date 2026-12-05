using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundFadeInEffectScreenEffectConverter))]
public class IFadeBackgroundFadeInEffectScreenEffect : IFadeBackgroundFadeInEffectTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeInEffectScreenEffect? FbInstance;

	protected new IFadeBackgroundFadeInEffectScreenEffect_SetValue? PocoInterface;

	public override EFadeBackgroundFadeInEffectType Type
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

	public virtual string ScreenEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScreenEffect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.ScreenEffect;
		}
		set
		{
			GetOrCreatePoco().ScreenEffect = value;
		}
	}

	private IFadeBackgroundFadeInEffectScreenEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundFadeInEffectScreenEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundFadeInEffectScreenEffect_SetValue());
	}

	public static IFadeBackgroundFadeInEffectScreenEffect Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeInEffectScreenEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffectScreenEffect
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundFadeInEffectScreenEffect CreateFromSetValue(IFadeBackgroundFadeInEffectScreenEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffectScreenEffect
		{
			PocoInterface = value
		};
	}

	public new IFadeBackgroundFadeInEffectScreenEffect_SetValue ToSetValue()
	{
		return new IFadeBackgroundFadeInEffectScreenEffect_SetValue
		{
			Type = Type,
			ScreenEffect = ScreenEffect
		};
	}
}
