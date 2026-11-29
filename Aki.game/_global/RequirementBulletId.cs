public class RequirementBulletId : IRequirement
{
	public required long[] BulletIds;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedBulletId;
}
