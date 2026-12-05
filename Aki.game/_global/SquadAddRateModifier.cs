public class SquadAddRateModifier : ISquadModifier
{
	public float Value;

	public ESquadCalcPolicy Type => ESquadCalcPolicy.AddRate;
}
