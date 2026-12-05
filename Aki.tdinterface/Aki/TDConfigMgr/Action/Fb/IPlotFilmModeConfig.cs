using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlotFilmModeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlotFilmModeConfig Instance;

	public virtual bool? IsAdaptFilmAspectRatio
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsAdaptFilmAspectRatio;
		}
	}

	public static IPlotFilmModeConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlotFilmModeConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlotFilmModeConfig
		{
			Instance = instance.Value
		};
	}
}
