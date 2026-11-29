public class RequirementMonsterGenre : IRequirement
{
	public required ERequirementTargetType RequireTargetType;

	public required int[] MonsterGenres;

	public EExtraEffectRequire Type => EExtraEffectRequire.MonsterGenre;
}
