public class BattlePassItemUseLogic : ItemUseLogicBase
{
	public override bool IsMatch(int itemId)
	{
		if (itemId != BattlePassModel.Instance.PrimaryItemId)
		{
			return itemId == BattlePassModel.Instance.AdvanceItemId;
		}
		return true;
	}

	public override void OnUse(int itemId, int num)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(BattlePassModel.Instance.GetBattlePassItemConfirmId(itemId));
		confirmBoxDataNew.FunctionMap.Add(2, confirmCallback);
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		void confirmCallback()
		{
			InventoryController.Instance.RequestItemUse(itemId, 1);
		}
	}
}
