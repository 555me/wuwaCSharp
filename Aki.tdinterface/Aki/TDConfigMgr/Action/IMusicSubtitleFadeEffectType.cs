using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMusicSubtitleFadeEffectType
{
	protected Aki.TDConfigMgr.Action.Fb.IMusicSubtitleFadeEffectType? FbInstance;

	protected IMusicSubtitleFadeEffectType_SetValue? PocoInterface;

	public virtual EMusicSubtitleFadeEffectType Type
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

	private IMusicSubtitleFadeEffectType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IMusicSubtitleFadeEffectType_SetValue());
	}

	public static IMusicSubtitleFadeEffectType Create(Aki.TDConfigMgr.Action.Fb.IMusicSubtitleFadeEffectType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMusicSubtitleFadeEffectType
		{
			FbInstance = instance
		};
	}

	public static IMusicSubtitleFadeEffectType CreateFromSetValue(IMusicSubtitleFadeEffectType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMusicSubtitleFadeEffectType
		{
			PocoInterface = value
		};
	}

	public IMusicSubtitleFadeEffectType_SetValue ToSetValue()
	{
		return new IMusicSubtitleFadeEffectType_SetValue
		{
			Type = Type
		};
	}
}
