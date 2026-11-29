using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcUiInteractOnChengXiaoShanShopT
{
	public ENpcUiInteractType Type { get; set; }

	public string EnterMontage { get; set; }

	public string StandByMontage { get; set; }

	public string ShopSuccessMontage { get; set; }

	public IPlayFlowT EnterFlow { get; set; }

	public IPlayFlowT ShopSuccessFlow { get; set; }

	public IPlayFlowT ShopFailedFlow { get; set; }

	public string UpgradeSequence { get; set; }

	public string FinishDeliverySequence { get; set; }

	public bool ShowNpcWhilePlayingSequence { get; set; }

	public byte NullMask { get; set; }

	public INpcUiInteractOnChengXiaoShanShopT()
	{
		Type = ENpcUiInteractType.HandInItem;
		EnterMontage = null;
		StandByMontage = null;
		ShopSuccessMontage = null;
		EnterFlow = null;
		ShopSuccessFlow = null;
		ShopFailedFlow = null;
		UpgradeSequence = null;
		FinishDeliverySequence = null;
		ShowNpcWhilePlayingSequence = false;
		NullMask = 0;
	}
}
