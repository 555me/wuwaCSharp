using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDetectBattleMonsterOnGround : IDetectBattleTagType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDetectBattleMonsterOnGround Instance;

	public override EDetectBattleTagType Type => (EDetectBattleTagType)Instance.Type;

	public static IDetectBattleMonsterOnGround Create(Aki.UniverseEditor.Interface.Fbs.Action.IDetectBattleMonsterOnGround? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDetectBattleMonsterOnGround
		{
			Instance = instance.Value
		};
	}
}
