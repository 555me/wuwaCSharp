namespace CSharpScript.Launcher.Download;

public class RequestFileInfo
{
	public string FileName = "";

	public string Url = "";

	public string SavePath = "";

	public long? Size;

	public string HashString = "";

	public bool bUseDownloadCache;
}
