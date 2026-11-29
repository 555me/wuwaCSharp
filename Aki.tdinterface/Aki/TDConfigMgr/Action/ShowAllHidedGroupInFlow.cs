using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ShowAllHidedGroupInFlow : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ShowAllHidedGroupInFlow? FbInstance;

	public static ShowAllHidedGroupInFlow Create(Aki.TDConfigMgr.Action.Fb.ShowAllHidedGroupInFlow? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ShowAllHidedGroupInFlow
		{
			FbInstance = instance
		};
	}
}
