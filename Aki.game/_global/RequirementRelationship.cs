using AkiClient.Game.Aki.Character.BaseCharacter;

public class RequirementRelationship : IRequirement
{
	public required ERequirementTargetType RequireTargetType1;

	public required ERequirementTargetType RequireTargetType2;

	public required ERelation Relationship;

	public EExtraEffectRequire Type => EExtraEffectRequire.Relationship;
}
