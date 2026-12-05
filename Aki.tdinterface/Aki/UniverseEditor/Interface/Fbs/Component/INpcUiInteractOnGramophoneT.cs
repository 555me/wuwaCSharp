using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class INpcUiInteractOnGramophoneT
{
	public ENpcUiInteractType Type { get; set; }

	public string EnterMontage { get; set; }

	public string StandByMontage { get; set; }

	public string SwitchMusicMontage { get; set; }

	public string ExitMontage { get; set; }

	public IPlayFlowT EnterFlow { get; set; }

	public IPlayFlowT FailedFlow { get; set; }

	public IPlayFlowT SuccessFlow { get; set; }

	public INpcUiInteractOnGramophoneT()
	{
		Type = ENpcUiInteractType.HandInItem;
		EnterMontage = null;
		StandByMontage = null;
		SwitchMusicMontage = null;
		ExitMontage = null;
		EnterFlow = null;
		FailedFlow = null;
		SuccessFlow = null;
	}
}
