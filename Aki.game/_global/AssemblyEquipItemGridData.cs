using CSharpScript.Game.Module.Inventory;

public class AssemblyEquipItemGridData : AssemblyGridData
{
	public InventoryDefine.EItemType ItemType;

	public int QualityId;

	public int ItemNum;

	public AssemblyEquipItemGridData()
	{
		ItemType = InventoryDefine.EItemType.Common;
		QualityId = 0;
		ItemNum = 0;
	}
}
