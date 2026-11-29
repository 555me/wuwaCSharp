using CSharpScript.Launcher.BaseConfig;

namespace CSharpScript.Launcher.Update;

public class PakListConfig
{
	public string Hash = "";

	public string Random = "";

	public string Key = "";

	public int UpdateTime;

	public PakListConfig()
	{
	}

	public PakListConfig(Partial<PakListConfig> data)
	{
		Hash = data.GetValue((PakListConfig d) => d.Hash) ?? "";
		Random = data.GetValue((PakListConfig d) => d.Random) ?? "";
		Key = data.GetValue((PakListConfig d) => d.Key) ?? "";
		UpdateTime = data.GetValue((PakListConfig d) => d.UpdateTime);
	}
}
