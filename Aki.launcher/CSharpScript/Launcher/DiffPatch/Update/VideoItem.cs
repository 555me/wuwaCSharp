using System.Text.Json.Serialization;
using CSharpScript.Launcher.Util.Json;

namespace CSharpScript.Launcher.DiffPatch.Update;

public class VideoItem
{
	public string PakName = "";

	[JsonConverter(typeof(TsBigIntJsonConverter))]
	public long PakSize;

	public string PakHash = "";

	public string SigName = "";

	[JsonConverter(typeof(TsBigIntJsonConverter))]
	public long SigSize;

	public string SigHash = "";
}
