using CSharpScript.Game.Module.Inventory;

public class MonthCardItemUseLogic : ItemUseLogicBase
{
	public override bool IsMatch(int itemId)
	{
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData == null)
		{
			return false;
		}
		if (!itemConfigData.Parameters.ContainsKey(13))
		{
			return itemConfigData.Parameters.ContainsKey(14);
		}
		return true;
	}

	public override void OnUse(int itemId, int num)
	{
		ItemUseLogic.TryUseMonthCardItem(itemId, num);
	}
}
