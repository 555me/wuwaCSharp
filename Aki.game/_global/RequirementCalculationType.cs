public class RequirementCalculationType : IRequirement
{
	public required ECalculationType[] CalculationTypes;

	public EExtraEffectRequire Type => EExtraEffectRequire.CalculateType;
}
