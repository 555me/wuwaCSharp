using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Launcher;

public class RemoteConfig
{
	public string PackageVersion = "";

	public string LauncherPackageVersion = "";

	public string LauncherVersion = "";

	public string ResourceVersion = "";

	public string ChangeList = "";

	public long? UpdateTime = 0L;

	public Dictionary<string, string>? LauncherIndexSha1;

	public Dictionary<string, string>? ResourceIndexSha1;

	public List<VersionItem>? Versions;

	public RemoteConfig()
	{
	}

	public RemoteConfig(Partial<RemoteConfig> data)
	{
		PackageVersion = data.GetValue((RemoteConfig r) => r.PackageVersion) ?? "";
		LauncherPackageVersion = data.GetValue((RemoteConfig r) => r.LauncherPackageVersion) ?? "";
		LauncherVersion = data.GetValue((RemoteConfig r) => r.LauncherVersion) ?? "";
		ResourceVersion = data.GetValue((RemoteConfig r) => r.ResourceVersion) ?? "";
		ChangeList = data.GetValue((RemoteConfig r) => r.ChangeList) ?? "";
		UpdateTime = data.GetValue((RemoteConfig r) => r.UpdateTime);
		LauncherIndexSha1 = new Dictionary<string, string>();
		Dictionary<string, string> value = data.GetValue((RemoteConfig d) => d.LauncherIndexSha1);
		if (value != null)
		{
			foreach (KeyValuePair<string, string> item in value)
			{
				LauncherIndexSha1[item.Key] = item.Value;
			}
		}
		ResourceIndexSha1 = new Dictionary<string, string>();
		Dictionary<string, string> value2 = data.GetValue((RemoteConfig d) => d.ResourceIndexSha1);
		if (value2 != null)
		{
			foreach (KeyValuePair<string, string> item2 in value2)
			{
				ResourceIndexSha1[item2.Key] = item2.Value;
			}
		}
		Versions = new List<VersionItem>();
		List<VersionItem> value3 = data.GetValue((RemoteConfig d) => d.Versions);
		if (value3 == null)
		{
			return;
		}
		foreach (VersionItem item3 in value3)
		{
			Versions.Add(new VersionItem(new Partial<VersionItem>(item3)));
		}
	}
}
