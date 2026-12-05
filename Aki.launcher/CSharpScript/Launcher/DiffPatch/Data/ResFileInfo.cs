using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.DiffPatch.Data;

[JsonConverter(typeof(ResFileInfoConverter))]
public class ResFileInfo
{
	public string Name = "";

	public long Size;

	public string Hash = "";
}
