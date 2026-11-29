namespace CSharpScript.Launcher.Download;

public class IPrefixDownloadResult
{
	public bool Complete;

	public float RemainedTime;

	public float SpendTime;

	public long DownloadedSize;

	public long CurrentFileSavedSize;

	public int? FileIndex;

	public EDownloadState DownloadState;

	public int HttpCode;
}
