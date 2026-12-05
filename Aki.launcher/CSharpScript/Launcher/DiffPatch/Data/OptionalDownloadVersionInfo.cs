using System.Collections.Generic;
using CSharpScript.Launcher.Define;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class OptionalDownloadVersionInfo : ResVersionInfo
{
	protected readonly string PackKey = "";

	public OptionalDownloadVersionInfo(string packageVersion, string remoteVersion, Dictionary<string, string> remoteManifestHash, string packKey)
		: base(packageVersion, remoteVersion, remoteManifestHash)
	{
		PackKey = packKey;
	}

	public override string GetResType()
	{
		return EResType.Optional.ToEnumString() + "_" + PackKey;
	}
}
