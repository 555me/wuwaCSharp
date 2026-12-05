using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISetBattleTagType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISetBattleTagType Instance;

	public virtual ESetBattleTagType Type => (ESetBattleTagType)Instance.Type;

	public static ISetBattleTagType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISetBattleTagType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISetBattleTagType
		{
			Instance = instance.Value
		};
	}
}
