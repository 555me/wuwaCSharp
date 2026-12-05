using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TakePlotPhoto : ActionParams
{
	private ITakePlotPhoto Instance;

	public static TakePlotPhoto Create(ITakePlotPhoto? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TakePlotPhoto
		{
			Instance = instance.Value
		};
	}
}
