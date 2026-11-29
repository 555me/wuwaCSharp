using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAreaBouns : IWorldLevelBonusType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAreaBouns Instance;

	public override EWorldLevelBonus Type => (EWorldLevelBonus)Instance.Type;

	public static IAreaBouns Create(Aki.UniverseEditor.Interface.Fbs.Component.IAreaBouns? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAreaBouns
		{
			Instance = instance.Value
		};
	}
}
