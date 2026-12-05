using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ShowAllHidedGroupInFlow : ActionParams
{
	private IShowAllHidedGroupInFlow Instance;

	public static ShowAllHidedGroupInFlow Create(IShowAllHidedGroupInFlow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ShowAllHidedGroupInFlow
		{
			Instance = instance.Value
		};
	}
}
