using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnChengXiaoShanShop_SetValue
{
	public ENpcUiInteractType Type;

	public string EnterMontage;

	public string StandByMontage;

	public string ShopSuccessMontage;

	public PlayFlow EnterFlow;

	public PlayFlow ShopSuccessFlow;

	public PlayFlow ShopFailedFlow;

	public string UpgradeSequence;

	public string FinishDeliverySequence;

	public bool? ShowNpcWhilePlayingSequence;
}
