using CSharpScript.Game.Common.Event;

public class ShipTowerItemUseLogic : ItemUseLogicBase
{
	public override bool CheckUseCondition(int itemId, int num)
	{
		return InventoryModel.Instance.GetCommonItemData(itemId) != null;
	}

	public override void OnUse(int itemId, int num)
	{
		EventSystem.Instance.Emit(EEventName.OpenActivityViewShipTower);
	}
}
