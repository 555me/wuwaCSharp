using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Launcher;

public class RemoteVersionConfig
{
	public string PackageVersion = "";

	public string LauncherPackageVersion = "";

	public string ChangeList = "";

	public long? UpdateTime = 0L;

	public Dictionary<string, VersionItem> ResVersions = new Dictionary<string, VersionItem>();

	public RemoteVersionConfig()
	{
	}

	public RemoteVersionConfig(Partial<RemoteVersionConfig> data)
	{
		PackageVersion = data.GetValue((RemoteVersionConfig r) => r.PackageVersion) ?? "";
		LauncherPackageVersion = data.GetValue((RemoteVersionConfig r) => r.LauncherPackageVersion) ?? "";
		ChangeList = data.GetValue((RemoteVersionConfig r) => r.ChangeList) ?? "";
		UpdateTime = data.GetValue((RemoteVersionConfig r) => r.UpdateTime);
		ResVersions = new Dictionary<string, VersionItem>();
		Dictionary<string, VersionItem> value = data.GetValue((RemoteVersionConfig d) => d.ResVersions);
		if (value == null)
		{
			return;
		}
		foreach (KeyValuePair<string, VersionItem> item in value)
		{
			ResVersions[item.Key] = new VersionItem(new Partial<VersionItem>(item.Value));
		}
	}
}
