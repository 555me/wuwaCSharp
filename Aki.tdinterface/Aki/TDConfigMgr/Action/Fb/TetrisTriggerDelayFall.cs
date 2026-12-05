using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TetrisTriggerDelayFall : ActionParams
{
	private ITetrisTriggerDelayFall Instance;

	public static TetrisTriggerDelayFall Create(ITetrisTriggerDelayFall? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TetrisTriggerDelayFall
		{
			Instance = instance.Value
		};
	}
}
