using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundImageConverter))]
public class IFadeBackgroundImage : IFadeBackgroundType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFadeBackgroundImage? FbInstance;

	protected new IFadeBackgroundImage_SetValue? PocoInterface;

	private IFadeBackgroundFadeInEffect _FadeInEffectCache;

	private bool _FadeInEffectInited;

	private IFadeBackgroundFadeOutEffect _FadeOutEffectCache;

	private bool _FadeOutEffectInited;

	public override EFadeBackgroundType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EFadeBackgroundType.Spine;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual string BackgroundImage
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BackgroundImage;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.BackgroundImage;
		}
		set
		{
			GetOrCreatePoco().BackgroundImage = value;
		}
	}

	public virtual IFadeBackgroundFadeInEffect? FadeInEffect
	{
		get
		{
			if (_FadeInEffectInited)
			{
				return _FadeInEffectCache;
			}
			_FadeInEffectInited = true;
			if (FbInstance != null)
			{
				_FadeInEffectCache = IFadeBackgroundFadeInEffect.Create(FbInstance.FadeInEffect);
			}
			else
			{
				_FadeInEffectCache = PocoInterface?.FadeInEffect;
			}
			return _FadeInEffectCache;
		}
		set
		{
			GetOrCreatePoco().FadeInEffect = value;
			_FadeInEffectInited = false;
		}
	}

	public virtual IFadeBackgroundFadeOutEffect? FadeOutEffect
	{
		get
		{
			if (_FadeOutEffectInited)
			{
				return _FadeOutEffectCache;
			}
			_FadeOutEffectInited = true;
			if (FbInstance != null)
			{
				_FadeOutEffectCache = IFadeBackgroundFadeOutEffect.Create(FbInstance.FadeOutEffect);
			}
			else
			{
				_FadeOutEffectCache = PocoInterface?.FadeOutEffect;
			}
			return _FadeOutEffectCache;
		}
		set
		{
			GetOrCreatePoco().FadeOutEffect = value;
			_FadeOutEffectInited = false;
		}
	}

	private IFadeBackgroundImage_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundImage 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundImage_SetValue());
	}

	public static IFadeBackgroundImage Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundImage? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundImage
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundImage CreateFromSetValue(IFadeBackgroundImage_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundImage
		{
			PocoInterface = value
		};
	}

	public new IFadeBackgroundImage_SetValue ToSetValue()
	{
		return new IFadeBackgroundImage_SetValue
		{
			Type = Type,
			BackgroundImage = BackgroundImage,
			FadeInEffect = FadeInEffect,
			FadeOutEffect = FadeOutEffect
		};
	}
}
