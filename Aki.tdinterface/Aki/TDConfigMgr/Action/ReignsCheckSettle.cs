using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ReignsCheckSettle : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ReignsCheckSettle? FbInstance;

	public static ReignsCheckSettle Create(Aki.TDConfigMgr.Action.Fb.ReignsCheckSettle? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ReignsCheckSettle
		{
			FbInstance = instance
		};
	}
}
