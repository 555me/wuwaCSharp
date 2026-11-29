public class RequirementWeaponType : IRequirement
{
	public required int[] WeaponTypes;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedWeaponType;
}
