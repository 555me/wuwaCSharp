using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundFadeInEffectBlackConverter))]
public class IFadeBackgroundFadeInEffectBlack : IFadeBackgroundFadeInEffectTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeInEffectBlack? FbInstance;

	protected new IFadeBackgroundFadeInEffectBlack_SetValue? PocoInterface;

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

	public virtual EFadeInScreenShowType FadeColor
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeColor;
			}
			if (PocoInterface == null)
			{
				return EFadeInScreenShowType.White;
			}
			return PocoInterface.FadeColor;
		}
		set
		{
			GetOrCreatePoco().FadeColor = value;
		}
	}

	public virtual float? FadeInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInTime;
			}
			return PocoInterface?.FadeInTime;
		}
		set
		{
			GetOrCreatePoco().FadeInTime = value;
		}
	}

	public virtual float? FadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutTime;
			}
			return PocoInterface?.FadeOutTime;
		}
		set
		{
			GetOrCreatePoco().FadeOutTime = value;
		}
	}

	private IFadeBackgroundFadeInEffectBlack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundFadeInEffectBlack 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundFadeInEffectBlack_SetValue());
	}

	public static IFadeBackgroundFadeInEffectBlack Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeInEffectBlack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffectBlack
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundFadeInEffectBlack CreateFromSetValue(IFadeBackgroundFadeInEffectBlack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeInEffectBlack
		{
			PocoInterface = value
		};
	}

	public new IFadeBackgroundFadeInEffectBlack_SetValue ToSetValue()
	{
		return new IFadeBackgroundFadeInEffectBlack_SetValue
		{
			Type = Type,
			FadeColor = FadeColor,
			FadeInTime = FadeInTime,
			FadeOutTime = FadeOutTime
		};
	}
}
