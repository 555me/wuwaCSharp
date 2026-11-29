using Aki.Protocol;

public class RequirementDamageSourceType : IRequirement
{
	public required bool CheckInclude;

	public required DamageSourceType[] DamageSourceTypes;

	public EExtraEffectRequire Type => EExtraEffectRequire.DamageSourceType;
}
