public class ThresholdListenerInfo : IThresholdListenerInfo
{
	public TThresholdListener Func { get; set; }

	public float Max { get; set; }

	public float Min { get; set; }

	public bool InInterval { get; set; }
}
