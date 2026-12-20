using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBlackRockGunAbilityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBlackRockGunAbilityBase Instance;

	public virtual EBlackRockGunAbility Type => (EBlackRockGunAbility)Instance.Type;

	public static IBlackRockGunAbilityBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IBlackRockGunAbilityBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBlackRockGunAbilityBase
		{
			Instance = instance.Value
		};
	}
}
