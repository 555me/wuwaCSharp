using System.Collections.Generic;
using CSharpScript.Launcher.Define;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class LauncherVersionInfo : ResVersionInfo
{
	public LauncherVersionInfo(string packageVersion, string remoteVersion, Dictionary<string, string> remoteManifestHashMap)
		: base(packageVersion, remoteVersion, remoteManifestHashMap)
	{
	}

	public override string GetResType()
	{
		return EResType.Launcher.ToEnumString();
	}
}
