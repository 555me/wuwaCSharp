using System.Collections.Generic;
using CSharpScript.Launcher.Define;

namespace CSharpScript.Launcher.DiffPatch.Data;

public class RoleVoiceItemVersionInfo : OptionalDownloadVersionInfo
{
	public RoleVoiceItemVersionInfo(string packageVersion, string remoteVersion, Dictionary<string, string> remoteManifestHash, string packKey)
		: base(packageVersion, remoteVersion, remoteManifestHash, packKey)
	{
	}

	public override string GetResType()
	{
		return "RoleVoice/" + PackKey;
	}

	protected override string GetVersionRecordKey()
	{
		return "Version_" + EResType.Optional.ToEnumString() + "_" + PackKey;
	}

	public override string GetManifestFileName()
	{
		return "";
	}

	public override bool NeedRecordMount()
	{
		return false;
	}

	public string GetPackKey()
	{
		return PackKey;
	}
}
