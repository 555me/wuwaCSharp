namespace CSharpScript.Launcher.DiffPatch.Data;

public class RequireFileInfo
{
	public readonly string RemoteRoute;

	public readonly string LocalPath;

	public readonly long Size;

	public readonly string Hash;

	public RequireFileInfo(string remoteRoute, string localPath, long size, string hash)
	{
		RemoteRoute = remoteRoute;
		LocalPath = localPath;
		Size = size;
		Hash = hash;
	}
}
