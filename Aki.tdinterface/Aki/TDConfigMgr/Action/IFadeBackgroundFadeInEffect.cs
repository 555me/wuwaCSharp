using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundFadeInEffectConverter))]
public class IFadeBackgroundFadeInEffect
{
	protected Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeInEffect? FbInstance;

	protected IFadeBackgroundFadeInEffect_SetValue? PocoInterface;

	public virtual IFadeBackgroundFadeInEffectTypeBase FadeInEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInEffect;
			}
			return PocoInterface?.FadeInEffect;
		}
		set
		{
			GetOrCreatePoco().FadeInEffect = value;
		}
	}

	private IFadeBackgroundFadeInEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundFadeInEffect 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundFadeInEffect_SetValue());
	}

	public static IFadeBackgroundFadeInEffect Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeInEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffect
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundFadeInEffect CreateFromSetValue(IFadeBackgroundFadeInEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffect
		{
			PocoInterface = value
		};
	}

	public IFadeBackgroundFadeInEffect_SetValue ToSetValue()
	{
		return new IFadeBackgroundFadeInEffect_SetValue
		{
			FadeInEffect = FadeInEffect
		};
	}
}
