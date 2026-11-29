public class RequirementPartTag : IRequirement
{
	public required int[] RequirePartTags;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedPartTag;
}
