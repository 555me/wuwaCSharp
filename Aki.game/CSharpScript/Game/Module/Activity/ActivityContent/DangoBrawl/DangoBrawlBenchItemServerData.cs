using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBenchItemServerData
{
	private readonly DangoBrawlBenchItemInfo ServerData;

	public int Uid => ServerData.Inst.Uid;

	public int ConfigId => ServerData.Inst.ConfigId;

	public DangoBrawlBenchItemServerData(DangoBrawlBenchItemInfo data)
	{
		ServerData = data;
	}
}
