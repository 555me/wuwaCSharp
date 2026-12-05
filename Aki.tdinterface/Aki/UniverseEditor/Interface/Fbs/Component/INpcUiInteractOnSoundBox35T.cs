using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcUiInteractOnSoundBox35T
{
	public ENpcUiInteractType Type { get; set; }

	public string EnterMontage { get; set; }

	public string StandByMontage { get; set; }

	public string ShopSuccessMontage { get; set; }

	public IPlayFlowT EnterFlow { get; set; }

	public IPlayFlowT ShopSuccessFlow { get; set; }

	public IPlayFlowT ShopFailedFlow { get; set; }

	public string UpgradeSequence { get; set; }

	public IPlayFlowT UpgradeFlow { get; set; }

	public TMontageConfigUnion ExitMontage { get; set; }

	public IPlayFlowT ExitFlow { get; set; }

	public INpcUiInteractOnSoundBox35T()
	{
		Type = ENpcUiInteractType.HandInItem;
		EnterMontage = null;
		StandByMontage = null;
		ShopSuccessMontage = null;
		EnterFlow = null;
		ShopSuccessFlow = null;
		ShopFailedFlow = null;
		UpgradeSequence = null;
		UpgradeFlow = null;
		ExitMontage = null;
		ExitFlow = null;
	}
}
