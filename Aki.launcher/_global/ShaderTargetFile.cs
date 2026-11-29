using CSharpScript.Launcher.DiffPatch.Data;

public sealed class ShaderTargetFile
{
	public string Path { get; }

	public long Size { get; }

	public string Sha1 { get; }

	public ShaderTargetFile(LocalFileInfo info)
	{
		Path = info.FilePath;
		Size = info.ExpectSize;
		Sha1 = info.GetHash();
	}
}
