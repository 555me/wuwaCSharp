using System.Collections.Generic;
using CSharpScript.Launcher.Define;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class ShaderVersionInfo : ResVersionInfo
{
	public ShaderVersionInfo(string packageVersion, string remoteVersion, Dictionary<string, string> remoteManifestHashMap)
		: base(packageVersion, remoteVersion, remoteManifestHashMap)
	{
	}

	public override string GetResType()
	{
		return EResType.Shader.ToEnumString();
	}
}
