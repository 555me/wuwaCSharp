using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcUiInteractOnAntiqueShopT
{
	public ENpcUiInteractType Type { get; set; }

	public string EnterMontage { get; set; }

	public string StandByMontage { get; set; }

	public string ShopSuccessMontage { get; set; }

	public IPlayFlowT EnterFlow { get; set; }

	public IPlayFlowT ShopSuccessFlow { get; set; }

	public IPlayFlowT ShopFailedFlow { get; set; }

	public string UpgradeSequence { get; set; }

	public TMontageConfigUnion ExitMontage { get; set; }

	public IPlayFlowT ExitFlow { get; set; }

	public INpcUiInteractOnAntiqueShopT()
	{
		Type = ENpcUiInteractType.HandInItem;
		EnterMontage = null;
		StandByMontage = null;
		ShopSuccessMontage = null;
		EnterFlow = null;
		ShopSuccessFlow = null;
		ShopFailedFlow = null;
		UpgradeSequence = null;
		ExitMontage = null;
		ExitFlow = null;
	}
}
