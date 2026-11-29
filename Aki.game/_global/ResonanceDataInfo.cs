public class ResonanceDataInfo
{
	public readonly int ResonId;

	public readonly bool IsOpen;

	public readonly int Increase;

	public ResonanceDataInfo(int resonId, bool isOpen, int increase)
	{
		ResonId = resonId;
		IsOpen = isOpen;
		Increase = increase;
	}
}
