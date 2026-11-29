using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITalkAkEvent
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITalkAkEvent Instance;

	public static ITalkAkEvent Create(Aki.UniverseEditor.Interface.Fbs.Action.ITalkAkEvent? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITalkAkEvent
		{
			Instance = instance.Value
		};
	}
}
