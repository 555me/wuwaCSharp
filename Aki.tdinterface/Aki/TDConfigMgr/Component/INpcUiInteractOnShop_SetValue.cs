using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnShop_SetValue
{
	public ENpcUiInteractType Type;

	public string EnterMontage;

	public string StandByMontage;

	public string ShopSuccessMontage;

	public PlayFlow? EnterFlow;

	public PlayFlow? ShopSuccessFlow;

	public PlayFlow? ShopFailedFlow;

	public PlayFlow? WorkingFlow;

	public IMontageConfig? ExitMontage;

	public PlayFlow? ExitFlow;
}
