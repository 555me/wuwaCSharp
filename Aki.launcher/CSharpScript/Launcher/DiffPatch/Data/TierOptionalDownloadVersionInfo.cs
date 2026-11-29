using System.Collections.Generic;
using CSharpScript.Launcher.Define;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class TierOptionalDownloadVersionInfo : OptionalDownloadVersionInfo
{
	private readonly string TierLabel;

	public TierOptionalDownloadVersionInfo(string packageVersion, string remoteVersion, Dictionary<string, string> remoteManifestHash, string packKey, string tierLabel)
		: base(packageVersion, remoteVersion, remoteManifestHash, packKey)
	{
		TierLabel = tierLabel;
	}

	public override string GetResType()
	{
		return $"{EResType.Optional.ToEnumString()}_{PackKey}_{TierLabel}";
	}
}
