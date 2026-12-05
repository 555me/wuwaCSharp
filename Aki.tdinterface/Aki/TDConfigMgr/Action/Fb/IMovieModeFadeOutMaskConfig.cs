using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMovieModeFadeOutMaskConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMovieModeFadeOutMaskConfig Instance;

	public virtual bool? IsEnableMask
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsEnableMask;
		}
	}

	public virtual float? TransitionTime
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.TransitionTime;
		}
	}

	public static IMovieModeFadeOutMaskConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IMovieModeFadeOutMaskConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMovieModeFadeOutMaskConfig
		{
			Instance = instance.Value
		};
	}
}
