public class SequenceData
{
	public readonly string SequenceName = "";

	public readonly bool IsBlock;

	public readonly string Tag = "";

	public bool NeedFinishEvent = true;

	public CustomPromise<bool>? StopPromise;

	public SequenceData(string sequenceName, bool isBlock, string tag, CustomPromise<bool>? stopPromise = null)
	{
		SequenceName = sequenceName;
		IsBlock = isBlock;
		Tag = tag;
		StopPromise = stopPromise;
	}
}
