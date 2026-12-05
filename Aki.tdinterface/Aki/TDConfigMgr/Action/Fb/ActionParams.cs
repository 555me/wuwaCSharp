using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ActionParams
{
	private IActionParams Instance;

	public static ActionParams Create(IActionParams? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ActionParams
		{
			Instance = instance.Value
		};
	}
}
