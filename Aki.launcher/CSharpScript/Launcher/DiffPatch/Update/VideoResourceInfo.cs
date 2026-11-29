namespace CSharpScript.Launcher.DiffPatch.Update;

public class VideoResourceInfo(string RemoteRoute, string LocalPath, string PakFileName, long PakSize, string PakHash, string SigFileName, long SigSize, string SigHash)
{
	public readonly string RemoteRoute = RemoteRoute;

	public readonly string LocalPath = LocalPath;

	public readonly string PakFileName = PakFileName;

	public readonly long PakSize = PakSize;

	public readonly string PakHash = PakHash;

	public readonly string SigFileName = SigFileName;

	public readonly long SigSize = SigSize;

	public readonly string SigHash = SigHash;
}
