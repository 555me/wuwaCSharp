public class VisionAssembleSuitItemData
{
	public int FetterGroupId;

	public int CurrentProgress;

	public int MaxProgress;

	public void Phrase(VisionFetterData data)
	{
		FetterGroupId = data.FetterGroupId;
		CurrentProgress = data.ActiveFetterGroupNum;
		MaxProgress = data.NeedActiveNum;
	}
}
