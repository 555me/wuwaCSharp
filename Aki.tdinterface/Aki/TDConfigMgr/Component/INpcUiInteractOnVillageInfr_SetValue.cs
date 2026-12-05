using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnVillageInfr_SetValue
{
	public ENpcUiInteractType Type;

	public IMontageConfig? EnterMontage;

	public IMontageConfig? DeliverSuccessMontage;

	public IMontageConfig? CompleteMontage;

	public PlayFlow? EnterFlow;

	public PlayFlow? DeliverSuccessFlow;

	public PlayFlow? CompleteFlow;
}
