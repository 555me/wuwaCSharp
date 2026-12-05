using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class WaitUntilLevelSequenceReachMark : ActionParams
{
	private IWaitUntilLevelSequenceReachMark Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual string Mark => Instance.Mark;

	public static WaitUntilLevelSequenceReachMark Create(IWaitUntilLevelSequenceReachMark? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new WaitUntilLevelSequenceReachMark
		{
			Instance = instance.Value
		};
	}
}
