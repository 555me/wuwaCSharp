using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IBlackRockGunMistAbility : IBlackRockGunAbilityBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IBlackRockGunMistAbility Instance;

	public override EBlackRockGunAbility Type => (EBlackRockGunAbility)Instance.Type;

	public static IBlackRockGunMistAbility Create(Aki.UniverseEditor.Interface.Fbs.Component.IBlackRockGunMistAbility? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IBlackRockGunMistAbility
		{
			Instance = instance.Value
		};
	}
}
