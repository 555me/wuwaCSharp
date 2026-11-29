namespace CSharpScript.Launcher.Update;

public class PatchFileInfo
{
	public string Name = "";

	public string FileUrl = "";

	public string SavePath = "";

	public bool NeedRestart;

	public int MountType;

	public long? PakSize;

	public string PakSha1 = "";

	public int MountOrder;

	public long? UtocSize;

	public string UtocSha1 = "";

	public long? UcasSize;

	public string UcasSha1 = "";

	public long? SigSize;

	public string SigSha1 = "";
}
