public class SquadOverrideModifier : ISquadModifier
{
	public float Value;

	public ESquadCalcPolicy Type => ESquadCalcPolicy.Override;
}
