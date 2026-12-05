public class SquadAddValueModifier : ISquadModifier
{
	public float Value;

	public ESquadCalcPolicy Type => ESquadCalcPolicy.AddValue;
}
