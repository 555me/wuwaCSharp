namespace CSharpScript.Launcher.Download;

public class IEvaluateResult
{
	public bool Complete;

	public int FileIndex;

	public long CurrentFileSavedSize;

	public EDownloadState DownloadState;

	public int HttpCode;

	public bool Skipped;
}
