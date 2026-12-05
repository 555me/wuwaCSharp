using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcUiInteractOnHandInItemT
{
	public ENpcUiInteractType Type { get; set; }

	public string EnterMontage { get; set; }

	public string StandByMontage { get; set; }

	public string HandInFailedMontage { get; set; }

	public IPlayFlowT EnterFlow { get; set; }

	public IPlayFlowT HandInFailedFlow { get; set; }

	public INpcUiInteractOnHandInItemT()
	{
		Type = ENpcUiInteractType.HandInItem;
		EnterMontage = null;
		StandByMontage = null;
		HandInFailedMontage = null;
		EnterFlow = null;
		HandInFailedFlow = null;
	}
}
