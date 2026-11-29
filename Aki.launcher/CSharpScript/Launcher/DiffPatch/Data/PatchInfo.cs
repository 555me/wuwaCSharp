using System.Collections.Generic;
using System.Text.Json.Serialization;
using CSharpScript.Launcher.Util.Json;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class PatchInfo
{
	public bool Group;

	public string GroupName = "";

	public ResFileInfo DiffFile;

	[JsonConverter(typeof(TsBigIntJsonConverter))]
	public long NewRefSize;

	public HashSet<string> NewFiles = new HashSet<string>();

	public HashSet<string> DelFiles = new HashSet<string>();

	public HashSet<string> ModFiles = new HashSet<string>();

	public HashSet<IdenticalPair> SameFiles = new HashSet<IdenticalPair>();
}
