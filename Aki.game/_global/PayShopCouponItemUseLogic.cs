public class PayShopCouponItemUseLogic : ItemUseLogicBase
{
	public override bool CheckUseCondition(int itemId, int num)
	{
		return InventoryModel.Instance.GetCommonItemData(itemId) != null;
	}

	public override void OnUse(int itemId, int num)
	{
		PayShopViewData payShopViewData = new PayShopViewData();
		payShopViewData.PayShopId = PayShopDefine.EPayShopTabType.SkinShop;
		PayShopController.Instance.OpenPayShopView(payShopViewData);
	}
}
