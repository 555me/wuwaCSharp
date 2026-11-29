using System.Collections.Generic;
using CSharpScript.Launcher.Define;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class TierResourceVersionInfo : ResourceVersionInfo
{
	private readonly string TierLabel;

	public TierResourceVersionInfo(string packageVersion, string remoteVersion, Dictionary<string, string> remoteManifestHashMap, string tierLabel)
		: base(packageVersion, remoteVersion, remoteManifestHashMap)
	{
		TierLabel = tierLabel;
	}

	public override string GetResType()
	{
		return EResType.Resource.ToEnumString() + "_" + TierLabel;
	}
}
