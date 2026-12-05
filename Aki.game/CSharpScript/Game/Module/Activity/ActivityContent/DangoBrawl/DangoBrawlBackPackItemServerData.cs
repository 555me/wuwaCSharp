using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBackPackItemServerData
{
	private readonly DangoBrawlNormalBagItemInfo ServerData;

	public int Uid => ServerData.Inst.Uid;

	public int ConfigId => ServerData.Inst.ConfigId;

	public EDangoBrawlRotate Rotate => (EDangoBrawlRotate)ServerData.Rotation;

	public DangoBrawlBackPackItemServerData(DangoBrawlNormalBagItemInfo data)
	{
		ServerData = data;
	}

	public PanelPos GetPosInPanel()
	{
		return new PanelPos(ServerData.Y, ServerData.X);
	}

	public static DangoBrawlBackPackItemServerData MakeData(int uid, int configId, PanelPos leftTopPos, EDangoBrawlRotate rotate)
	{
		DangoBrawlNormalBagItemInfo val = DangoBrawlNormalBagItemInfo.Create();
		DangoBrawlBaseItemInfo val2 = DangoBrawlBaseItemInfo.Create();
		val2.Uid = uid;
		val2.ConfigId = configId;
		val.Inst = val2;
		val.X = leftTopPos.ColIndex;
		val.Y = leftTopPos.RowIndex;
		val.Rotation = (int)rotate;
		return new DangoBrawlBackPackItemServerData(val);
	}
}
