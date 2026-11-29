using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IWorldLevelBonusType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IWorldLevelBonusType Instance;

	public virtual EWorldLevelBonus Type => (EWorldLevelBonus)Instance.Type;

	public static IWorldLevelBonusType Create(Aki.UniverseEditor.Interface.Fbs.Component.IWorldLevelBonusType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWorldLevelBonusType
		{
			Instance = instance.Value
		};
	}
}
