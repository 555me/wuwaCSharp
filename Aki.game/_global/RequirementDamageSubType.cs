public class RequirementDamageSubType : IRequirement
{
	public required ERequirementsIncludeType IncludeType;

	public required int[] DamageSubTypes;

	public EExtraEffectRequire Type => EExtraEffectRequire.DamageSubType;
}
