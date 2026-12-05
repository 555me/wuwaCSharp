using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundFadeOutEffectScreenEffectConverter))]
public class IFadeBackgroundFadeOutEffectScreenEffect : IFadeBackgroundFadeOutEffectTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeOutEffectScreenEffect? FbInstance;

	protected new IFadeBackgroundFadeOutEffectScreenEffect_SetValue? PocoInterface;

	public override EFadeBackgroundFadeOutEffectType Type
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

	private IFadeBackgroundFadeOutEffectScreenEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundFadeOutEffectScreenEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundFadeOutEffectScreenEffect_SetValue());
	}

	public static IFadeBackgroundFadeOutEffectScreenEffect Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeOutEffectScreenEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffectScreenEffect
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundFadeOutEffectScreenEffect CreateFromSetValue(IFadeBackgroundFadeOutEffectScreenEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffectScreenEffect
		{
			PocoInterface = value
		};
	}

	public new IFadeBackgroundFadeOutEffectScreenEffect_SetValue ToSetValue()
	{
		return new IFadeBackgroundFadeOutEffectScreenEffect_SetValue
		{
			Type = Type,
			ScreenEffect = ScreenEffect
		};
	}
}
