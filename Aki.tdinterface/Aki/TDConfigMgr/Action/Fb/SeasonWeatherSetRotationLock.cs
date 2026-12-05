using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SeasonWeatherSetRotationLock : ActionParams
{
	private ISeasonWeatherSetRotationLock Instance;

	public virtual bool IsLocked => Instance.IsLocked;

	public static SeasonWeatherSetRotationLock Create(ISeasonWeatherSetRotationLock? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SeasonWeatherSetRotationLock
		{
			Instance = instance.Value
		};
	}
}
