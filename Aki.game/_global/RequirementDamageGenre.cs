public class RequirementDamageGenre : IRequirement
{
	public required int[] DamageTypes;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedDamageGenre;
}
