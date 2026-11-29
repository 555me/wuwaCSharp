public class RequirementSkillId : IRequirement
{
	public required long[] SkillIds;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedSkillId;
}
