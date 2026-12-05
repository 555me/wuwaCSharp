using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISendBattleStateType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISendBattleStateType Instance;

	public virtual ESetBattleStateType Type => (ESetBattleStateType)Instance.Type;

	public static ISendBattleStateType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISendBattleStateType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISendBattleStateType
		{
			Instance = instance.Value
		};
	}
}
