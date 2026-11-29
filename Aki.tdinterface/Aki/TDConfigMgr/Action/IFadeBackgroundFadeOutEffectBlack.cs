using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundFadeOutEffectBlackConverter))]
public class IFadeBackgroundFadeOutEffectBlack : IFadeBackgroundFadeOutEffectTypeBase
{
	protected new Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeOutEffectBlack? FbInstance;

	protected new IFadeBackgroundFadeOutEffectBlack_SetValue? PocoInterface;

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

	private IFadeBackgroundFadeOutEffectBlack_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundFadeOutEffectBlack 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundFadeOutEffectBlack_SetValue());
	}

	public static IFadeBackgroundFadeOutEffectBlack Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundFadeOutEffectBlack? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffectBlack
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundFadeOutEffectBlack CreateFromSetValue(IFadeBackgroundFadeOutEffectBlack_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundFadeOutEffectBlack
		{
			PocoInterface = value
		};
	}

	public new IFadeBackgroundFadeOutEffectBlack_SetValue ToSetValue()
	{
		return new IFadeBackgroundFadeOutEffectBlack_SetValue
		{
			Type = Type,
			FadeColor = FadeColor,
			FadeInTime = FadeInTime,
			FadeOutTime = FadeOutTime
		};
	}
}
