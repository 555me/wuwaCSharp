public class RequirementBattleFlags : IRequirement
{
	public required string[] BattleFlags;

	public EExtraEffectRequire Type => EExtraEffectRequire.BattleFlags;
}
