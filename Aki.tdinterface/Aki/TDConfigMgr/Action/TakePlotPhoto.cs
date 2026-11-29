using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TakePlotPhoto : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TakePlotPhoto? FbInstance;

	public static TakePlotPhoto Create(Aki.TDConfigMgr.Action.Fb.TakePlotPhoto? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TakePlotPhoto
		{
			FbInstance = instance
		};
	}
}
