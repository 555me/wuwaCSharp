public class PackageSpaceModel
{
	public long DownloadSize;

	public long SavedSize;

	public long PatchPeak;

	public long PatchNetDelta;

	public long CopySize;

	public void Reset()
	{
		DownloadSize = 0L;
		SavedSize = 0L;
		PatchPeak = 0L;
		PatchNetDelta = 0L;
		CopySize = 0L;
	}
}
