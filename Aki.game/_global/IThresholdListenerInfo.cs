public interface IThresholdListenerInfo
{
	TThresholdListener Func { get; set; }

	float Max { get; set; }

	float Min { get; set; }

	bool InInterval { get; set; }
}
