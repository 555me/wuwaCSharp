public class RequirementTagExistence : IRequirement
{
	public required bool IsExist;

	public required ERequirementTargetType RequireTargetType;

	public required int[] RequireTagContainer;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedTagExistence;
}
