public class SquadAdvancedMulModifier : ISquadModifier
{
	public float Value;

	public ESquadCalcPolicy Type => ESquadCalcPolicy.AdvancedMul;
}
