using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ClientSetPlayerOperationRestriction : ActionParams
{
	private IClientSetPlayerOperationRestriction Instance;

	public virtual EPlayerOperationType Type => (EPlayerOperationType)Instance.Type;

	public static ClientSetPlayerOperationRestriction Create(IClientSetPlayerOperationRestriction? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ClientSetPlayerOperationRestriction
		{
			Instance = instance.Value
		};
	}
}
