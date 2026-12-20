using System.Reflection;

namespace CSharpScript.Launcher.DiffPatch.Data;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
public sealed class PatchTaskTarget
{
	public string Name { get; set; } = "";

	public string FilePath { get; set; } = "";

	public string RemoteRoute { get; set; } = "";

	public long Size { get; set; }

	public string Hash { get; set; } = "";
}
