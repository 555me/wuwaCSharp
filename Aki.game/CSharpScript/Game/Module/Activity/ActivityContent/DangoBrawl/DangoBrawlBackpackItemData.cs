namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBackpackItemData : DangoBrawlItemBase
{
	private DangoBrawlBackPackItemServerData ServerData;

	private PanelPos LeftTopPos;

	private PanelPos[] PanelPosList;

	private PanelPos[] StarPanelPosList;

	private EDangoBrawlRotate Rotate;

	public PanelPos[] MyPanelPosList => PanelPosList;

	public PanelPos[] MyStarPanelPosList => StarPanelPosList;

	public PanelPos MyLeftTopPos
	{
		get
		{
			return LeftTopPos;
		}
		set
		{
			LeftTopPos = value;
		}
	}

	public EDangoBrawlRotate MyRotation
	{
		get
		{
			return Rotate;
		}
		set
		{
			Rotate = value;
			PanelPosList = DangoBrawlUtil.RotatePanelPosList(ServerData.ConfigId, value);
			StarPanelPosList = DangoBrawlUtil.RotateStarPanelPosList(ServerData.ConfigId, value);
		}
	}

	public ItemSucAnchor? MyLastAnchor { get; set; }

	public DangoBrawlBackpackItemData(DangoBrawlBackPackItemServerData serverData)
		: base(serverData.Uid, serverData.ConfigId)
	{
		ServerData = serverData;
		Rotate = serverData.Rotate;
		LeftTopPos = serverData.GetPosInPanel();
		PanelPosList = DangoBrawlUtil.RotatePanelPosList(serverData.ConfigId, serverData.Rotate);
		StarPanelPosList = DangoBrawlUtil.RotateStarPanelPosList(serverData.ConfigId, serverData.Rotate);
	}
}
