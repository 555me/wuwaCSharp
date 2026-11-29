using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMechExecute : IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMechExecute Instance;

	public override EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static IMechExecute Create(Aki.UniverseEditor.Interface.Fbs.Action.IMechExecute? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMechExecute
		{
			Instance = instance.Value
		};
	}
}
