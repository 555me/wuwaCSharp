public class RequirementCritical : IRequirement
{
	public required bool IsCritical;

	public EExtraEffectRequire Type => EExtraEffectRequire.ShouldCritical;
}
