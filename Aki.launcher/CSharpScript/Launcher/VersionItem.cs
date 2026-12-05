using System.Collections.Generic;
using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Launcher;

public class VersionItem
{
	public string Name = "";

	public string Version = "";

	public Dictionary<string, string> IndexSha1 = new Dictionary<string, string>();

	public VersionItem()
	{
	}

	public VersionItem(Partial<VersionItem> data)
	{
		Name = data.GetValue((VersionItem v) => v.Name) ?? "";
		Version = data.GetValue((VersionItem v) => v.Version) ?? "";
		IndexSha1 = new Dictionary<string, string>();
		Dictionary<string, string> value = data.GetValue((VersionItem v) => v.IndexSha1);
		if (value == null)
		{
			return;
		}
		foreach (KeyValuePair<string, string> item in value)
		{
			IndexSha1[item.Key] = item.Value;
		}
	}
}
