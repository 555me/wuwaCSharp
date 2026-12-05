public class RequirementSkillGenre : IRequirement
{
	public required int[] SkillGenres;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedSkillGenre;
}
