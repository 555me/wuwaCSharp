public class RequirementChangeWeaknessType : IRequirement
{
	public required EChangeWeaknessType ChangeWeaknessType;

	public EExtraEffectRequire Type => EExtraEffectRequire.ChangeWeaknessType;
}
