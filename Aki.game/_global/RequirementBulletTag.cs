public class RequirementBulletTag : IRequirement
{
	public required int[] RequireBulletTags;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedBulletTag;
}
