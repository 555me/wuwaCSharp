namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOutBackpackItemData : DangoBrawlItemBase
{
	private PanelPos LeftTopPosInternal = new PanelPos(0, 0);

	private PanelPos[] PanelPosListInternal;

	private PanelPos[] StarPanelPosListInternal;

	private EDangoBrawlRotate RotateInternal;

	public PanelPos LeftTopPos
	{
		get
		{
			return LeftTopPosInternal;
		}
		set
		{
			LeftTopPosInternal = value;
		}
	}

	public PanelPos[] PanelPosList => PanelPosListInternal;

	public PanelPos[] StarPanelPosList => StarPanelPosListInternal;

	public EDangoBrawlRotate Rotate
	{
		get
		{
			return RotateInternal;
		}
		set
		{
			RotateInternal = value;
			PanelPosListInternal = DangoBrawlUtil.RotatePanelPosList(MyConfigId, value);
			StarPanelPosListInternal = DangoBrawlUtil.RotateStarPanelPosList(MyConfigId, value);
		}
	}

	public DangoBrawlOutBackpackItemData(int configId)
		: this(0, configId)
	{
	}

	public DangoBrawlOutBackpackItemData(int uid, int configId, EDangoBrawlRotate rotate = EDangoBrawlRotate.Direction0)
		: base(uid, configId)
	{
		RotateInternal = rotate;
		PanelPosListInternal = DangoBrawlUtil.RotatePanelPosList(configId, rotate);
		StarPanelPosListInternal = DangoBrawlUtil.RotateStarPanelPosList(configId, rotate);
	}
}
