using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class SetPlayerOperationRestriction : ActionParams
{
	private ISetPlayerOperationRestriction Instance;

	public virtual EPlayerOperationType Type => (EPlayerOperationType)Instance.Type;

	public static SetPlayerOperationRestriction Create(ISetPlayerOperationRestriction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new SetPlayerOperationRestriction
		{
			Instance = instance.Value
		};
	}
}
