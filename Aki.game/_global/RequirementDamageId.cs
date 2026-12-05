public class RequirementDamageId : IRequirement
{
	public required long[] DamageIds;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedDamageId;
}
