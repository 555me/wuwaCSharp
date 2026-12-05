public class RequirementSmashType : IRequirement
{
	public required int[] SmashTypes;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedSmashType;
}
