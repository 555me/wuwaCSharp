public class PowerItemUseLogic : ItemUseLogicBase
{
	public override bool IsMatch(int itemId)
	{
		return itemId == 10800;
	}

	public override void OnUse(int itemId, int num)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		PowerController.Instance.OpenPowerRecoveryExchangeView((EPowerRecoveryItem)itemId);
	}
}
