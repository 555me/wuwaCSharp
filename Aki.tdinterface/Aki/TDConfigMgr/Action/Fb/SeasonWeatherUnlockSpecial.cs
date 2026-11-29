using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SeasonWeatherUnlockSpecial : ActionParams
{
	private ISeasonWeatherUnlockSpecial Instance;

	public virtual int Weather => Instance.Weather;

	public static SeasonWeatherUnlockSpecial Create(ISeasonWeatherUnlockSpecial? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SeasonWeatherUnlockSpecial
		{
			Instance = instance.Value
		};
	}
}
