using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBlackRockGunBounceAbility : IBlackRockGunAbilityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBlackRockGunBounceAbility Instance;

	public override EBlackRockGunAbility Type => (EBlackRockGunAbility)Instance.Type;

	public static IBlackRockGunBounceAbility Create(Aki.UniverseEditor.Interface.Fbs.Component.IBlackRockGunBounceAbility? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBlackRockGunBounceAbility
		{
			Instance = instance.Value
		};
	}
}
