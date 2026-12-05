namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBackpackGridData
{
	private readonly PanelPos PanelPos;

	private EDangoBrawlGridEquipState State;

	private int EquipBagPackId = -1;

	private int EquipItemId = -1;

	public PanelPos GridPanelPos => PanelPos;

	public EDangoBrawlGridEquipState GridState => State;

	public int GridEquipBagId
	{
		get
		{
			return EquipBagPackId;
		}
		private set
		{
			if (value == -1)
			{
				State &= ~EDangoBrawlGridEquipState.Bag;
			}
			else
			{
				State |= EDangoBrawlGridEquipState.Bag;
			}
			EquipBagPackId = value;
		}
	}

	public int GridEquipBagItemId
	{
		get
		{
			return EquipItemId;
		}
		private set
		{
			if (value == -1)
			{
				State &= ~EDangoBrawlGridEquipState.BagItem;
			}
			else
			{
				State |= EDangoBrawlGridEquipState.BagItem;
			}
			EquipItemId = value;
		}
	}

	public DangoBrawlBackpackGridData(PanelPos panelPos)
	{
		PanelPos = panelPos;
	}

	public bool EquipBagPackItem(int val, EDangoBrawlTemplateType type)
	{
		if (type == EDangoBrawlTemplateType.Bag)
		{
			GridEquipBagId = val;
			return true;
		}
		GridEquipBagItemId = val;
		return false;
	}

	public bool UnEquipBagPackItem(EDangoBrawlTemplateType type)
	{
		if (type == EDangoBrawlTemplateType.Bag)
		{
			GridEquipBagId = -1;
			return true;
		}
		GridEquipBagItemId = -1;
		return false;
	}

	public bool IsCanEquipBagPackItem(EDangoBrawlTemplateType type)
	{
		if (type == EDangoBrawlTemplateType.Bag)
		{
			return (State & EDangoBrawlGridEquipState.Bag) == 0;
		}
		if ((State & EDangoBrawlGridEquipState.Bag) != 0)
		{
			return (State & EDangoBrawlGridEquipState.BagItem) == 0;
		}
		return false;
	}
}
