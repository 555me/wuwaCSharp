using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcUiInteractOnShopNewT
{
	public ENpcUiInteractType Type { get; set; }

	public TMontageConfigUnion EnterMontage { get; set; }

	public TMontageConfigUnion StandByMontage { get; set; }

	public TMontageConfigUnion ShopSuccessMontage { get; set; }

	public IPlayFlowT EnterFlow { get; set; }

	public IPlayFlowT ShopSuccessFlow { get; set; }

	public IPlayFlowT ShopFailedFlow { get; set; }

	public IPlayFlowT WorkingFlow { get; set; }

	public TMontageConfigUnion ExitMontage { get; set; }

	public IPlayFlowT ExitFlow { get; set; }

	public INpcUiInteractOnShopNewT()
	{
		Type = ENpcUiInteractType.HandInItem;
		EnterMontage = null;
		StandByMontage = null;
		ShopSuccessMontage = null;
		EnterFlow = null;
		ShopSuccessFlow = null;
		ShopFailedFlow = null;
		WorkingFlow = null;
		ExitMontage = null;
		ExitFlow = null;
	}
}
