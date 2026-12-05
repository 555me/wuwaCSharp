using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExecClientBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExecClientBattleActionType Instance;

	public virtual EExecClientBattleActionType Type => (EExecClientBattleActionType)Instance.Type;

	public static IExecClientBattleActionType Create(Aki.UniverseEditor.Interface.Fbs.Action.IExecClientBattleActionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExecClientBattleActionType
		{
			Instance = instance.Value
		};
	}
}
