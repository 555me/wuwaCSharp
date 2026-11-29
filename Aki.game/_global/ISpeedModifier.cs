public interface ISpeedModifier
{
	EModifierType Type { get; set; }

	float Value { get; set; }

	int Priority { get; set; }
}
