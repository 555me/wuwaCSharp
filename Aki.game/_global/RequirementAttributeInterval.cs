using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class RequirementAttributeInterval : IRequirement
{
	public required ERequirementTargetType RequireTargetType;

	public required AttributeIntervalCheck RequireInterval;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedLifeInterval;
}
