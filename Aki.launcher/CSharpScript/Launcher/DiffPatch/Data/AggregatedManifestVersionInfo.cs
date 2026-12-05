using System.Collections.Generic;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class AggregatedManifestVersionInfo : ResVersionInfo
{
	public AggregatedManifestVersionInfo(string packageVersion, string remoteVersion, Dictionary<string, string> remoteManifestHashMap)
		: base(packageVersion, remoteVersion, remoteManifestHashMap)
	{
	}

	public override string GetResType()
	{
		return "Aggregated";
	}

	public override string GetManifestFileName()
	{
		return "ManifestAggregated";
	}
}
