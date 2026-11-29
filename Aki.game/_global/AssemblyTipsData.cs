using System.Collections.Generic;
using CSharpScript.Game.Module.Inventory;

public class AssemblyTipsData
{
	public ERouletteGridType GridType;

	public int GridId;

	public string Title;

	public InventoryDefine.EQuality BgQuality;

	public bool IsIconTexture;

	public string IconPath;

	public int HelpId;

	public string TextMain;

	public string TextSub;

	public List<IGetWayItemData> GetWayData;

	public (int, int) CanSetItemNum;

	public Dictionary<int, int> NeedItemMap;

	public List<int> Authorization;

	public bool ShowPhantomInteractEquipment;

	public AssemblyTipsData()
	{
		GridType = ERouletteGridType.Explore;
		GridId = 0;
		Title = "";
		BgQuality = InventoryDefine.EQuality.White;
		IsIconTexture = false;
		IconPath = "";
		HelpId = 0;
		TextMain = "";
		TextSub = "";
		GetWayData = new List<IGetWayItemData>();
		CanSetItemNum = (0, 0);
		NeedItemMap = new Dictionary<int, int>();
		Authorization = new List<int>();
		ShowPhantomInteractEquipment = false;
	}
}
