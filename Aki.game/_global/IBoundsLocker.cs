public interface IBoundsLocker
{
	bool LockUpperBounds { get; set; }

	bool LockLowerBounds { get; set; }

	float UpperPercent { get; set; }

	float UpperOffset { get; set; }

	float LowerPercent { get; set; }

	float LowerOffset { get; set; }
}
