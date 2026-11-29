using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class DangoAbyssGotoNextFloor : ActionParams
{
	private IDangoAbyssGotoNextFloor Instance;

	public static DangoAbyssGotoNextFloor Create(IDangoAbyssGotoNextFloor? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new DangoAbyssGotoNextFloor
		{
			Instance = instance.Value
		};
	}
}
