using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayFlow : ActionParams
{
	private IPlayFlow Instance;

	public virtual string FlowListName => Instance.FlowListName;

	public virtual int FlowId => Instance.FlowId;

	public virtual int StateId => Instance.StateId;

	public virtual string? FlowGuid => Instance.FlowGuid;

	public static PlayFlow Create(IPlayFlow? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayFlow
		{
			Instance = instance.Value
		};
	}
}
