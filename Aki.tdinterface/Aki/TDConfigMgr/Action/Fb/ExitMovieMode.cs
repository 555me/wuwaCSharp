using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ExitMovieMode : ActionParams
{
	private IExitMovieMode Instance;

	private Aki.TDConfigMgr.Action.IEnterMovieModeDurationType _DurationTypeCache;

	private bool _DurationTypeInited;

	private IMovieModeFadeOutMaskConfig? _FadeOutMaskConfigCache;

	private bool _FadeOutMaskConfigInited;

	public virtual float? BorderAnimDuration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.BorderAnimDuration;
		}
	}

	public virtual Aki.TDConfigMgr.Action.IEnterMovieModeDurationType DurationType
	{
		get
		{
			if (_DurationTypeInited)
			{
				return _DurationTypeCache;
			}
			_DurationTypeInited = true;
			_DurationTypeCache = ActionReadHelper.ReadExitMovieMode_DurationType(Instance);
			return _DurationTypeCache;
		}
	}

	public virtual IMovieModeFadeOutMaskConfig? FadeOutMaskConfig
	{
		get
		{
			if (_FadeOutMaskConfigInited)
			{
				return _FadeOutMaskConfigCache;
			}
			_FadeOutMaskConfigInited = true;
			_FadeOutMaskConfigCache = IMovieModeFadeOutMaskConfig.Create(Instance.FadeOutMaskConfig);
			return _FadeOutMaskConfigCache;
		}
	}

	public static ExitMovieMode Create(IExitMovieMode? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ExitMovieMode
		{
			Instance = instance.Value
		};
	}
}
