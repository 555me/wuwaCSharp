public class SpeedModifier : ISpeedModifier
{
	public EModifierType Type { get; set; }

	public float Value { get; set; }

	public int Priority { get; set; }
}
