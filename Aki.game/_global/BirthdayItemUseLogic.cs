public class BirthdayItemUseLogic : ItemUseLogicBase
{
	public override bool CheckUseCondition(int itemId, int num)
	{
		return InventoryModel.Instance.GetCommonItemData(itemId) != null;
	}

	public override void OnUse(int itemId, int num)
	{
		BirthdayController.Instance.UseBirthdayItem(itemId);
	}
}
