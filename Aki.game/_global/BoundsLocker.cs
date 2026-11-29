public class BoundsLocker : IBoundsLocker
{
	public bool LockUpperBounds { get; set; }

	public bool LockLowerBounds { get; set; }

	public float UpperPercent { get; set; }

	public float UpperOffset { get; set; }

	public float LowerPercent { get; set; }

	public float LowerOffset { get; set; }
}
