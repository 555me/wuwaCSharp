using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDetectBattleTagType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDetectBattleTagType Instance;

	public virtual EDetectBattleTagType Type => (EDetectBattleTagType)Instance.Type;

	public static IDetectBattleTagType Create(Aki.UniverseEditor.Interface.Fbs.Action.IDetectBattleTagType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDetectBattleTagType
		{
			Instance = instance.Value
		};
	}
}
