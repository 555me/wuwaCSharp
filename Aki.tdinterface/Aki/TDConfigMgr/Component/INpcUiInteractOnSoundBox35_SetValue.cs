using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class INpcUiInteractOnSoundBox35_SetValue
{
	public ENpcUiInteractType Type;

	public string EnterMontage;

	public string StandByMontage;

	public string ShopSuccessMontage;

	public PlayFlow EnterFlow;

	public PlayFlow ShopSuccessFlow;

	public PlayFlow ShopFailedFlow;

	public string? UpgradeSequence;

	public PlayFlow? UpgradeFlow;

	public IMontageConfig? ExitMontage;

	public PlayFlow? ExitFlow;
}
