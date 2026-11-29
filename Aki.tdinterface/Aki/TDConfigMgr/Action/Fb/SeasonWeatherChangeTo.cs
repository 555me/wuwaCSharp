using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SeasonWeatherChangeTo : ActionParams
{
	private ISeasonWeatherChangeTo Instance;

	public virtual int Season => Instance.Season;

	public virtual int? Weather
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.Weather;
		}
	}

	public static SeasonWeatherChangeTo Create(ISeasonWeatherChangeTo? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SeasonWeatherChangeTo
		{
			Instance = instance.Value
		};
	}
}
