using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IExecBattleActionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IExecBattleActionType Instance;

	public virtual EExecBattleActionType Type => (EExecBattleActionType)Instance.Type;

	public static IExecBattleActionType Create(Aki.UniverseEditor.Interface.Fbs.Action.IExecBattleActionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IExecBattleActionType
		{
			Instance = instance.Value
		};
	}
}
