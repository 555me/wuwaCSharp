using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMusicSubtitleFadeInOutEffect : IMusicSubtitleFadeEffectType
{
	protected new Aki.TDConfigMgr.Action.Fb.IMusicSubtitleFadeInOutEffect? FbInstance;

	protected new IMusicSubtitleFadeInOutEffect_SetValue? PocoInterface;

	public override EMusicSubtitleFadeEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EMusicSubtitleFadeEffectType.FadeInOut;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual float FadeInTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeInTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeInTime;
		}
		set
		{
			GetOrCreatePoco().FadeInTime = value;
		}
	}

	public virtual float FadeOutTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FadeOutTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.FadeOutTime;
		}
		set
		{
			GetOrCreatePoco().FadeOutTime = value;
		}
	}

	private IMusicSubtitleFadeInOutEffect_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMusicSubtitleFadeInOutEffect_SetValue());
	}

	public static IMusicSubtitleFadeInOutEffect Create(Aki.TDConfigMgr.Action.Fb.IMusicSubtitleFadeInOutEffect? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMusicSubtitleFadeInOutEffect
		{
			FbInstance = instance
		};
	}

	public static IMusicSubtitleFadeInOutEffect CreateFromSetValue(IMusicSubtitleFadeInOutEffect_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMusicSubtitleFadeInOutEffect
		{
			PocoInterface = value
		};
	}

	public new IMusicSubtitleFadeInOutEffect_SetValue ToSetValue()
	{
		return new IMusicSubtitleFadeInOutEffect_SetValue
		{
			Type = Type,
			FadeInTime = FadeInTime,
			FadeOutTime = FadeOutTime
		};
	}
}
