using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnHandInItem_SetValue
{
	public ENpcUiInteractType Type;

	public string EnterMontage;

	public string StandByMontage;

	public string HandInFailedMontage;

	public PlayFlow? EnterFlow;

	public PlayFlow? HandInFailedFlow;
}
