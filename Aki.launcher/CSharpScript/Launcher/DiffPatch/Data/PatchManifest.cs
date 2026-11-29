using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.DiffPatch.Data;

[JsonConverter(typeof(PatchManifestConverter))]
public class PatchManifest
{
	public List<ResFileInfo> BaseFiles = new List<ResFileInfo>();

	public List<ResFileInfo> PatchFiles = new List<ResFileInfo>();

	public Dictionary<string, List<PatchInfo>> BaseDiffMap = new Dictionary<string, List<PatchInfo>>();

	public Dictionary<string, List<PatchInfo>> CurDiffMap = new Dictionary<string, List<PatchInfo>>();

	public Dictionary<string, List<PatchInfo>> RevertMap = new Dictionary<string, List<PatchInfo>>();
}
