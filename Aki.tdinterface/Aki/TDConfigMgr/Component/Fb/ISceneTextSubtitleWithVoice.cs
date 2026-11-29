using Aki.TDConfigMgr.Action.Fb;
using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ISceneTextSubtitleWithVoice : ISceneTextTypeBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextSubtitleWithVoice Instance;

	private PlayFlow? _ContentCache;

	private bool _ContentInited;

	public override ESceneTextType Type => (ESceneTextType)Instance.Type;

	public virtual PlayFlow Content
	{
		get
		{
			if (_ContentInited)
			{
				return _ContentCache;
			}
			_ContentInited = true;
			_ContentCache = PlayFlow.Create(Instance.Content);
			return _ContentCache;
		}
	}

	public virtual int FontSize => Instance.FontSize;

	public virtual float BoxWidth => Instance.BoxWidth;

	public virtual float BoxHeight => Instance.BoxHeight;

	public virtual float? Duration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Duration;
		}
	}

	public virtual bool? AutoHide
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.AutoHide;
		}
	}

	public virtual ESceneTextFadeInEffect? FadeInEffect
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return (ESceneTextFadeInEffect)Instance.FadeInEffect;
		}
	}

	public virtual ESceneTextFadeOutEffect? FadeOutEffect
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return (ESceneTextFadeOutEffect)Instance.FadeOutEffect;
		}
	}

	public static ISceneTextSubtitleWithVoice Create(Aki.UniverseEditor.Interface.Fbs.Component.ISceneTextSubtitleWithVoice? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISceneTextSubtitleWithVoice
		{
			Instance = instance.Value
		};
	}
}
