using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcUiInteractOnVillageInfrT
{
	public ENpcUiInteractType Type { get; set; }

	public TMontageConfigUnion EnterMontage { get; set; }

	public TMontageConfigUnion DeliverSuccessMontage { get; set; }

	public TMontageConfigUnion CompleteMontage { get; set; }

	public IPlayFlowT EnterFlow { get; set; }

	public IPlayFlowT DeliverSuccessFlow { get; set; }

	public IPlayFlowT CompleteFlow { get; set; }

	public INpcUiInteractOnVillageInfrT()
	{
		Type = ENpcUiInteractType.HandInItem;
		EnterMontage = null;
		DeliverSuccessMontage = null;
		CompleteMontage = null;
		EnterFlow = null;
		DeliverSuccessFlow = null;
		CompleteFlow = null;
	}
}
