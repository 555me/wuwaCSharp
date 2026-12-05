public class RequirementBuffStackCount : IRequirement
{
	public required long BuffId;

	public required ERequirementTargetType RequireTargetType;

	public required int MinStack;

	public required int MaxStack;

	public EExtraEffectRequire Type => EExtraEffectRequire.BuffStackCount;
}
