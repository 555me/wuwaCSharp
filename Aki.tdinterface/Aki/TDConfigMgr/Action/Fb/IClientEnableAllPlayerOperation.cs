using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IClientEnableAllPlayerOperation : ClientSetPlayerOperationRestriction
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IClientEnableAllPlayerOperation Instance;

	public override EPlayerOperationType Type => (EPlayerOperationType)Instance.Type;

	public static IClientEnableAllPlayerOperation Create(Aki.UniverseEditor.Interface.Fbs.Action.IClientEnableAllPlayerOperation? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IClientEnableAllPlayerOperation
		{
			Instance = instance.Value
		};
	}
}
