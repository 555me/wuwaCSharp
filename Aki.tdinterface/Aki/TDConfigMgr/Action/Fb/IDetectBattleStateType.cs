using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDetectBattleStateType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDetectBattleStateType Instance;

	public virtual EDetectBattleConditionType Type => (EDetectBattleConditionType)Instance.Type;

	public static IDetectBattleStateType Create(Aki.UniverseEditor.Interface.Fbs.Action.IDetectBattleStateType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDetectBattleStateType
		{
			Instance = instance.Value
		};
	}
}
