using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnShopNew_SetValue
{
	public ENpcUiInteractType Type;

	public IMontageConfig? EnterMontage;

	public IMontageConfig? StandByMontage;

	public IMontageConfig? ShopSuccessMontage;

	public PlayFlow? EnterFlow;

	public PlayFlow? ShopSuccessFlow;

	public PlayFlow? ShopFailedFlow;

	public PlayFlow? WorkingFlow;

	public IMontageConfig? ExitMontage;

	public PlayFlow? ExitFlow;
}
