using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundFadeOutEffectConverter))]
public class IFadeBackgroundFadeOutEffect
{
	protected Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeOutEffect? FbInstance;

	protected IFadeBackgroundFadeOutEffect_SetValue? PocoInterface;

	public virtual IFadeBackgroundFadeOutEffectTypeBase FadeOutEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutEffect;
			}
			return PocoInterface?.FadeOutEffect;
		}
		set
		{
			GetOrCreatePoco().FadeOutEffect = value;
		}
	}

	private IFadeBackgroundFadeOutEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundFadeOutEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundFadeOutEffect_SetValue());
	}

	public static IFadeBackgroundFadeOutEffect Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeOutEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffect
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundFadeOutEffect CreateFromSetValue(IFadeBackgroundFadeOutEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffect
		{
			PocoInterface = value
		};
	}

	public IFadeBackgroundFadeOutEffect_SetValue ToSetValue()
	{
		return new IFadeBackgroundFadeOutEffect_SetValue
		{
			FadeOutEffect = FadeOutEffect
		};
	}
}
