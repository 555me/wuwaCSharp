using Aki.Protocol.Summon;

public class RequirementFollowTagExistence : IRequirement
{
	public required ESummonType SummonType;

	public required int SummonIndex;

	public required bool IsExist;

	public required ERequirementTargetType RequireTargetType;

	public required int[] RequireTagContainer;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedFollowTagExistence;
}
