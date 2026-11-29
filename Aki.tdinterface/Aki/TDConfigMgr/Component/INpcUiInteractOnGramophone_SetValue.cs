using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnGramophone_SetValue
{
	public ENpcUiInteractType Type;

	public string EnterMontage;

	public string StandByMontage;

	public string SwitchMusicMontage;

	public string ExitMontage;

	public PlayFlow? EnterFlow;

	public PlayFlow? FailedFlow;

	public PlayFlow? SuccessFlow;
}
