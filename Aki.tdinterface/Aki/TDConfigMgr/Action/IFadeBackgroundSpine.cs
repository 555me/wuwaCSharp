using System;
using System.Text.Json.Serialization;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

[JsonConverter(typeof(IFadeBackgroundSpineConverter))]
public class IFadeBackgroundSpine : IFadeBackgroundType
{
	protected new Aki.TDConfigMgr.Action.Fb.IFadeBackgroundSpine? FbInstance;

	protected new IFadeBackgroundSpine_SetValue? PocoInterface;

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

	public virtual int SpineId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpineId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SpineId;
		}
		set
		{
			GetOrCreatePoco().SpineId = value;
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

	private IFadeBackgroundSpine_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IFadeBackgroundSpine 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IFadeBackgroundSpine_SetValue());
	}

	public static IFadeBackgroundSpine Create(Aki.TDConfigMgr.Action.Fb.IFadeBackgroundSpine? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IFadeBackgroundSpine
		{
			FbInstance = instance
		};
	}

	public static IFadeBackgroundSpine CreateFromSetValue(IFadeBackgroundSpine_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IFadeBackgroundSpine
		{
			PocoInterface = value
		};
	}

	public new IFadeBackgroundSpine_SetValue ToSetValue()
	{
		return new IFadeBackgroundSpine_SetValue
		{
			Type = Type,
			SpineId = SpineId,
			FadeInEffect = FadeInEffect,
			FadeOutEffect = FadeOutEffect
		};
	}
}
