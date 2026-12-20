namespace CSharpScript.Core.GameBudgetAllocator;

public enum BucketOnceStopReason
{
	Empty,
	TimeExhausted,
	Cancelled,
	NoProgress,
	HighLoad
}
