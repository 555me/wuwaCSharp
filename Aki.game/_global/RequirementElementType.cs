using CSharpScript.Game.NewWorld.Character.Common.Component.Abilities;

public class RequirementElementType : IRequirement
{
	public required EElementType[] ElementTypes;

	public EExtraEffectRequire Type => EExtraEffectRequire.SpecifiedElementType;
}
