using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ISceneTextSubtitleWithVoice : ISceneTextTypeBase
{
	protected new Aki.TDConfigMgr.Component.Fb.ISceneTextSubtitleWithVoice? FbInstance;

	protected new ISceneTextSubtitleWithVoice_SetValue? PocoInterface;

	private PlayFlow _ContentCache;

	private bool _ContentInited;

	public override ESceneTextType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESceneTextType.SubtitleWithVoice;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual PlayFlow Content
	{
		get
		{
			if (_ContentInited)
			{
				return _ContentCache;
			}
			_ContentInited = true;
			if (FbInstance != null)
			{
				_ContentCache = PlayFlow.Create(FbInstance.Content);
			}
			else
			{
				_ContentCache = PocoInterface?.Content;
			}
			return _ContentCache;
		}
		set
		{
			GetOrCreatePoco().Content = value;
			_ContentInited = false;
		}
	}

	public virtual int FontSize
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.FontSize;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.FontSize;
		}
		set
		{
			GetOrCreatePoco().FontSize = value;
		}
	}

	public virtual float BoxWidth
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BoxWidth;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.BoxWidth;
		}
		set
		{
			GetOrCreatePoco().BoxWidth = value;
		}
	}

	public virtual float BoxHeight
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.BoxHeight;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.BoxHeight;
		}
		set
		{
			GetOrCreatePoco().BoxHeight = value;
		}
	}

	public virtual float? Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			return PocoInterface?.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual bool? AutoHide
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AutoHide;
			}
			return PocoInterface?.AutoHide;
		}
		set
		{
			GetOrCreatePoco().AutoHide = value;
		}
	}

	public virtual ESceneTextFadeInEffect? FadeInEffect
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

	public virtual ESceneTextFadeOutEffect? FadeOutEffect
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

	private ISceneTextSubtitleWithVoice_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISceneTextSubtitleWithVoice 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISceneTextSubtitleWithVoice_SetValue());
	}

	public static ISceneTextSubtitleWithVoice Create(Aki.TDConfigMgr.Component.Fb.ISceneTextSubtitleWithVoice? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISceneTextSubtitleWithVoice
		{
			FbInstance = instance
		};
	}

	public static ISceneTextSubtitleWithVoice CreateFromSetValue(ISceneTextSubtitleWithVoice_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISceneTextSubtitleWithVoice
		{
			PocoInterface = value
		};
	}

	public new ISceneTextSubtitleWithVoice_SetValue ToSetValue()
	{
		return new ISceneTextSubtitleWithVoice_SetValue
		{
			Type = Type,
			Content = Content,
			FontSize = FontSize,
			BoxWidth = BoxWidth,
			BoxHeight = BoxHeight,
			Duration = Duration,
			AutoHide = AutoHide,
			FadeInEffect = FadeInEffect,
			FadeOutEffect = FadeOutEffect
		};
	}
}
